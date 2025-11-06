using UnityEngine;
using UnityEngine.UI;
using Fusion;

public class StatueHealth : NetworkBehaviour
{
    [Header("Estadísticas")]
    public float maxHealth = 100f;

    [Networked] public float CurrentHealth { get; set; }

    [Header("UI")]
    public Slider healthSlider;
    public Text healthText;

    public override void Spawned()
    {
        if (HasStateAuthority)
            CurrentHealth = maxHealth;

        UpdateUI();
    }

    public void TakeDamage(float amount)
    {
        if (!HasStateAuthority) return;

        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        UpdateUI();

        if (CurrentHealth <= 0)
        {
            OnDestroyed();
        }
    }

    private void UpdateUI()
    {
        if (healthSlider != null)
        {
            healthSlider.value = CurrentHealth / maxHealth;
        }

        if (healthText != null)
        {
            healthText.text = $"Estatua: {Mathf.CeilToInt(CurrentHealth)} / {maxHealth}";
        }
    }

    private void OnDestroyed()
    {
        Debug.Log("💀 La estatua fue destruida. Fin del juego.");
        // Aquí podrías notificar al GameManager para detener la partida
    }
}
