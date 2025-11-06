using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Fusion;
using Fusion.Sockets; 

public class GameManager : NetworkBehaviour, IPlayerJoined, IPlayerLeft
{
    public static GameManager Instance => instance;
    private static GameManager instance;

    [Header("Configuración")]
    [Tooltip("Máximo número de jugadores permitidos")]
    public int maxPlayers = 4;

    [Tooltip("Segundos para el pre-match (start countdown cuando >=2 jugadores)")]
    public float preMatchSeconds = 20f;

    [Tooltip("Segundos antes de iniciar cada oleada (pre-wave)")]
    public float preWaveSeconds = 10f;

    [Tooltip("Segundos entre oleadas al terminar una")]
    public float betweenWavesSeconds = 10f;

    [Tooltip("Enemigos iniciales en la oleada 1")]
    public int enemiesInFirstWave = 5;
    
    public EnemySpawner enemySpawner;

    [Header("Debug / UI (opcional)")]
    public UnityEngine.UI.Text statusText; // asignar en Inspector (clientes leerán valores networked)

    // ---------------- Networked (sincronizados) ----------------
    // número de jugadores conectados (sólo el host escribe)
    [Networked] public int NetworkPlayerCount { get; set; }

    // Estado del juego - se sincroniza a todos
    public enum GameState { WaitingForPlayers, PreMatchCountdown, PreWaveCountdown, InWave, BetweenWaves }
    [Networked] public GameState State { get; set; }

    // TickTimers (Fusion TickTimer) para manejar contadores sincronizados en el host
    [Networked] TickTimer PreMatchTimer { get; set; }
    [Networked] TickTimer PreWaveTimer { get; set; }
    [Networked] TickTimer BetweenWavesTimer { get; set; }

    // Contadores de oleadas / enemigos
    [Networked] public int CurrentWave { get; set; }           // empieza en 0
    [Networked] public int EnemiesThisWave { get; set; }      // cantidad objetivo de enemigos para la oleada
    [Networked] public int EnemiesAlive { get; set; }         // enemigos actualmente vivos

    // ----------------- Fin Networked -----------------

    // Acceso al runner para llamadas fáciles
    private NetworkRunner runner => Runner;

    #region Unity / LifeCycle
    public override void Spawned()
    {
        base.Spawned();

        // Singleton sencillo en escena (cada cliente tendrá la referencia; la autoridad real la maneja HasStateAuthority)
        if (instance == null) instance = this;

        // Inicialización por defecto en el estado de espera
        if (HasStateAuthority)
        {
            NetworkPlayerCount = 0;
            State = GameState.WaitingForPlayers;
            CurrentWave = 0;
            EnemiesThisWave = enemiesInFirstWave;
            EnemiesAlive = 0;

            // Aseguramos que timers estén "vacíos"
            PreMatchTimer = TickTimer.None;
            PreWaveTimer = TickTimer.None;
            BetweenWavesTimer = TickTimer.None;
        }
    }
    #endregion

    #region Player Join / Leave (IPlayerJoined / IPlayerLeft)
    // Llamado en cada runner cuando un jugador se une. Ejecutar lógica sólo en el autoritativo (Host/StateAuthority).
    public void PlayerJoined(PlayerRef player)
    {
        if (!HasStateAuthority) return;

        // Incrementar contador (tope en maxPlayers)
        NetworkPlayerCount = Math.Min(maxPlayers, NetworkPlayerCount + 1);

        // Si tras el join hay al menos 2 jugadores -> iniciar o reiniciar PreMatch countdown
        if (NetworkPlayerCount >= 2)
        {
            // Si ya estamos en PreMatch simplemente reiniciamos el timer
            StartOrResetPreMatchTimer();
        }

        // Si estabamos en WaitingForPlayers y ahora >=2 => cambiar estado a PreMatchCountdown
        if (State == GameState.WaitingForPlayers && NetworkPlayerCount >= 2)
        {
            State = GameState.PreMatchCountdown;
        }
    }

    public void PlayerLeft(PlayerRef player)
    {
        if (!HasStateAuthority) return;

        NetworkPlayerCount = Math.Max(0, NetworkPlayerCount - 1);

        // Si baja a menos de 2 jugadores, volvemos a waiting y cancelamos timers previa partida
        if (NetworkPlayerCount < 2)
        {
            State = GameState.WaitingForPlayers;
            PreMatchTimer = TickTimer.None;
        }
    }
    #endregion

    #region Timers y lógica autoritativa (FixedUpdateNetwork)
    // FixedUpdateNetwork corre en el contexto de la simulación y es el lugar correcto para lógica de juego sincronizada.
    public override void FixedUpdateNetwork()
    {
        if (HasStateAuthority)
        {
            // Host controla la lógica de progresión del juego
            switch (State)
            {
                case GameState.WaitingForPlayers:
                    if (NetworkPlayerCount >= 2)
                    {
                        State = GameState.PreMatchCountdown;
                        StartOrResetPreMatchTimer();
                    }
                    break;

                case GameState.PreMatchCountdown:
                    if (PreMatchTimer.Expired(Runner))
                    {
                        State = GameState.PreWaveCountdown;
                        PreWaveTimer = TickTimer.CreateFromSeconds(Runner, preWaveSeconds);
                    }
                    break;

                case GameState.PreWaveCountdown:
                    if (PreWaveTimer.Expired(Runner))
                    {
                        CurrentWave++;
                        EnemiesThisWave = enemiesInFirstWave + (CurrentWave - 1) * 2;
                        EnemiesAlive = EnemiesThisWave;
                        State = GameState.InWave;

                        StartWave(CurrentWave, EnemiesThisWave);
                    }
                    break;

                case GameState.InWave:
                    if (EnemiesAlive <= 0)
                    {
                        State = GameState.BetweenWaves;
                        BetweenWavesTimer = TickTimer.CreateFromSeconds(Runner, betweenWavesSeconds);
                    }
                    break;

                case GameState.BetweenWaves:
                    if (BetweenWavesTimer.Expired(Runner))
                    {
                        State = GameState.PreWaveCountdown;
                        PreWaveTimer = TickTimer.CreateFromSeconds(Runner, preWaveSeconds);
                    }
                    break;
            }
        }

        // 💡 Todos los jugadores (host y clientes) actualizan su UI localmente
        UpdateClientUI();
    }
    #endregion

    #region Helpers: Timers / Wave management / UI
    private void StartOrResetPreMatchTimer()
    {
        // Solo host
        if (!HasStateAuthority) return;

        // Reiniciamos el PreMatch timer a los segundos configurados
        PreMatchTimer = TickTimer.CreateFromSeconds(Runner, preMatchSeconds);

        // Estado ya debe ser PreMatchCountdown
        State = GameState.PreMatchCountdown;
    }

    private void StartWave(int waveIndex, int enemyCount)
    {
        Debug.Log($"[Host] Iniciando oleada {waveIndex} con {enemyCount} enemigos.");

        if (enemySpawner != null)
            enemySpawner.StartSpawning(enemyCount);

        // Mantener conteo
        EnemiesAlive = enemyCount;
    }

    public void ReportEnemyDead()
    {
        if (!HasStateAuthority) return;
        EnemiesAlive = Math.Max(0, EnemiesAlive - 1);
    }

    private void UpdateClientUI()
    {
        if (statusText == null) return;

        // Aseguramos que todos ven el mismo estado replicado
        switch (State)
        {
            case GameState.WaitingForPlayers:
                statusText.text = $"Esperando jugadores... ({NetworkPlayerCount}/2 mínimo)";
                break;

            case GameState.PreMatchCountdown:
                float remainingPreMatch = PreMatchTimer.IsRunning ? (float)PreMatchTimer.RemainingTime(Runner) : 0f;
                statusText.text = $"Partida en {Mathf.CeilToInt(remainingPreMatch)}s - Jugadores: {NetworkPlayerCount}/{maxPlayers}";
                break;

            case GameState.PreWaveCountdown:
                float remainingPreWave = PreWaveTimer.IsRunning ? (float)PreWaveTimer.RemainingTime(Runner) : 0f;
                statusText.text = $"Oleada {CurrentWave + 1} en {Mathf.CeilToInt(remainingPreWave)}s";
                break;

            case GameState.InWave:
                statusText.text = $"Oleada {CurrentWave} - Enemigos vivos: {EnemiesAlive}/{EnemiesThisWave}";
                break;

            case GameState.BetweenWaves:
                float remBetween = BetweenWavesTimer.IsRunning ? (float)BetweenWavesTimer.RemainingTime(Runner) : 0f;
                statusText.text = $"Siguiente oleada en {Mathf.CeilToInt(remBetween)}s";
                break;
        }

        // Para verificar si el cliente recibe datos
        // Debug.Log($"[{Runner.LocalPlayer}] UI actualizada - Estado: {State}, Enemigos: {EnemiesAlive}");
    }


    #endregion
}
