using System.Linq;
using System.Threading.Tasks;
using Fusion;
using Fusion.Sockets;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AlwaysShowBootstrapGUI : MonoBehaviour
{
    private NetworkRunner _runner;

    private void OnGUI()
    {
        // Si ya hay un runner no mostramos botones (evita re-iniciar)
        if (_runner == null)
        {
            GUILayout.BeginArea(new Rect(20, 20, 300, 200), "Fusion GUI", GUI.skin.window);
            if (GUILayout.Button("Start as Host")) StartGame(GameMode.Host);
            if (GUILayout.Button("Start as Client")) StartGame(GameMode.Client);
            if (GUILayout.Button("Start as Shared")) StartGame(GameMode.Shared);
            GUILayout.EndArea();
        }
    }

    // Nota: usamos async void porque OnGUI -> callback sin await directo.
    // Si prefieres puedes hacer async Task y llamarlo desde un wrapper.
    async void StartGame(GameMode mode)
    {
        // Evitar dobles arranques
        if (_runner != null) return;

        // Creamos/obtenemos el runner
        _runner = gameObject.AddComponent<NetworkRunner>();
        _runner.ProvideInput = true; // si tu juego proporciona input

        // --- Construir NetworkSceneInfo correctamente ---
        // 1) Obtenemos el SceneRef desde el build index actual
        var buildIndex = SceneManager.GetActiveScene().buildIndex;
        var sceneRef = SceneRef.FromIndex(buildIndex);

        // 2) Creamos la info de escena NetworkSceneInfo y la rellenamos
        var sceneInfo = new NetworkSceneInfo();
        if (sceneRef.IsValid)
        {
            // AddSceneRef devuelve el índice interno o -1 si falla
            int addedIndex = sceneInfo.AddSceneRef(sceneRef, LoadSceneMode.Single, LocalPhysicsMode.None, true);
            if (addedIndex < 0)
            {
                Debug.LogWarning("No se pudo añadir SceneRef a NetworkSceneInfo.");
            }
        }
        else
        {
            Debug.LogWarning("SceneRef no es válida. ¿La escena está en Build Settings?");
        }

        // 3) Preparamos StartGameArgs usando sceneInfo (no un int)
        var startArgs = new StartGameArgs()
        {
            GameMode = mode,
            SessionName = "TestRoom",
            Scene = sceneInfo, // <- aquí pasamos NetworkSceneInfo
            SceneManager = gameObject.AddComponent<NetworkSceneManagerDefault>()
        };

        // Iniciar la sesión (await para evitar bloqueos)
        await _runner.StartGame(startArgs);

        Debug.Log($"Runner started as {mode}");
    }
}
