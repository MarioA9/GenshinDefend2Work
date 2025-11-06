using UnityEngine;
using UnityEngine.UI;

public class CharacterSelector : MonoBehaviour
{
    public static CharacterSelector Instance;

    [Header("Botones de selección")]
    public Button mavuikaButton;
    public Button raidenButton;
    public Button furinaButton;
    public Button zhongliButton;

    [Header("Personaje seleccionado")]
    public string selectedCharacter;

    private string[] allCharacters = { "Mavuika", "Raiden", "Furina", "Zhongli" };

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject); // Persistente entre escenas
    }

    private void Start()
    {
        // Asigna eventos de click
        mavuikaButton.onClick.AddListener(() => SelectCharacter("Mavuika"));
        raidenButton.onClick.AddListener(() => SelectCharacter("Raiden"));
        furinaButton.onClick.AddListener(() => SelectCharacter("Furina"));
        zhongliButton.onClick.AddListener(() => SelectCharacter("Zhongli"));
    }

    private void SelectCharacter(string name)
    {
        selectedCharacter = name;
        Debug.Log($"✅ Seleccionaste: {name}");
    }

    public string GetCharacter()
    {
        // Si no eligió, asigna uno aleatorio
        if (string.IsNullOrEmpty(selectedCharacter))
        {
            selectedCharacter = allCharacters[Random.Range(0, allCharacters.Length)];
            Debug.Log($"⚠️ No seleccionó personaje, se asignó aleatorio: {selectedCharacter}");
        }
        return selectedCharacter;
    }
}
