using UnityEngine;
using TMPro;
using System;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 200;
    private int currentHealth;
    [SerializeField] private TextMeshProUGUI healthText;

    private void Awake()
    {
        currentHealth = maxHealth;
        UpdateHealthText();
    }

    public void TakeDamage(int damageTaken)
    {
        currentHealth = Mathf.Clamp(currentHealth - damageTaken, 0, maxHealth);
        UpdateHealthText();
    }

    public bool IsDead()
    {
        return currentHealth <= 0;
    }

    private void UpdateHealthText()
    {
        healthText.text = $"HP: {currentHealth}";
    }
}
