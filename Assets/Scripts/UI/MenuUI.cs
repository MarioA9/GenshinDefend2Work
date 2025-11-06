using UnityEngine;

public class MenuUI : MonoBehaviour
{
    public void JoinGame()
    {
        // Guarda la selección antes de iniciar
        string selected = CharacterSelector.Instance.GetCharacter();
        PlayerInfo.Instance.SetUsername(selected);
        Debug.Log($"Jugador entrará con: {selected}");

        NetworkManager.singleton.StartGame();
    }
}
