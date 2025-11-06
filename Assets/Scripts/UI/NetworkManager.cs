using UnityEngine;
using UnityEngine.SceneManagement;
using Fusion;

public class NetworkManager : MonoBehaviour
{
    public static NetworkManager singleton;
    public static NetworkManager Instance => singleton;
    public NetworkRunner runner;

    private void Awake()
    {
        if (singleton != null && singleton != this)
        {
            Destroy(gameObject);
            return;
        }
        singleton = this;

        if (runner == null)
        {
            runner = gameObject.AddComponent<NetworkRunner>();
            runner.ProvideInput = true;
        }
    }

    public async void StartGame()
    {
        var sceneInfo = new NetworkSceneInfo();
        sceneInfo.AddSceneRef(SceneRef.FromIndex(SceneManager.GetActiveScene().buildIndex), LoadSceneMode.Additive);

        var args = new StartGameArgs()
        {
            GameMode = GameMode.Shared,
            SessionName = "Skibidi",
            Scene = sceneInfo,
            SceneManager = runner.GetComponent<NetworkSceneManagerDefault>()
        };

        // 🔹 Inicia la sesión
        await runner.StartGame(args);
        Debug.Log("✅ Sesión iniciada correctamente");

        // 🔹 REGISTRA EL INPUT HANDLER (muy importante)
        var inputHandler = FindObjectOfType<InputHandler>();
        if (inputHandler != null)
        {
            runner.AddCallbacks(inputHandler);
            Debug.Log("🎮 InputHandler conectado al runner");
        }
        else
        {
            Debug.LogWarning("⚠️ No se encontró InputHandler en la escena");
        }
    }

}