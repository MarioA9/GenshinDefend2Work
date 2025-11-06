using UnityEngine;
using Fusion;

public class PlayerSpawner : SimulationBehaviour, IPlayerJoined
{
    [Header("Prefabs de personajes (asigna desde el Inspector)")]
    public GameObject mavuikaPrefab;
    public GameObject raidenPrefab;
    public GameObject furinaPrefab;
    public GameObject zhongliPrefab;

    [Header("Puntos de aparición para hasta 4 jugadores")]
    public Transform[] spawnPoints; // Asigna los puntos desde el Inspector (mínimo 4)

    public void PlayerJoined(PlayerRef player)
    {
        // Solo el Runner local spawnea su propio jugador
        if (player == Runner.LocalPlayer)
        {
            // 1️⃣ Determinar punto de aparición
            int index = player.RawEncoded % spawnPoints.Length;
            Vector3 spawnPos = spawnPoints[index].position;
            Quaternion spawnRot = spawnPoints[index].rotation;

            // 2️⃣ Obtener el personaje seleccionado
            string selectedCharacter = PlayerInfo.Instance != null
                ? PlayerInfo.Instance.username
                : null;

            if (string.IsNullOrEmpty(selectedCharacter))
            {
                // Si no se seleccionó, asignar uno aleatorio
                string[] chars = { "Mavuika", "Raiden", "Furina", "Zhongli" };
                selectedCharacter = chars[Random.Range(0, chars.Length)];
                Debug.Log($"⚠️ No se seleccionó personaje, se asignó aleatorio: {selectedCharacter}");
            }

            // 3️⃣ Obtener el prefab correspondiente
            GameObject prefabToSpawn = GetCharacterPrefab(selectedCharacter);

            if (prefabToSpawn == null)
            {
                Debug.LogError($"❌ No se encontró prefab para el personaje '{selectedCharacter}'. Usando Mavuika por defecto.");
                prefabToSpawn = mavuikaPrefab;
            }

            // 4️⃣ Spawnear el personaje elegido
            Runner.Spawn(prefabToSpawn, spawnPos, spawnRot, player);
            Debug.Log($"✅ Jugador {player.PlayerId} ha spawneado como {selectedCharacter}");
        }
    }

    private GameObject GetCharacterPrefab(string name)
    {
        switch (name)
        {
            case "Mavuika": return mavuikaPrefab;
            case "Raiden": return raidenPrefab;
            case "Furina": return furinaPrefab;
            case "Zhongli": return zhongliPrefab;
            default: return null;
        }
    }
}
