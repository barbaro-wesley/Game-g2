using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] int maxHealth = 3;
    [SerializeField] bool autoCreateWorldBar = true;
    int currentHealth;
    public int Current => currentHealth;
    public int Max => maxHealth;
    public bool IsDead => currentHealth <= 0;

    void Awake()
    {
        currentHealth = maxHealth;
        if (autoCreateWorldBar && GetComponent<WorldHealthBar>() == null)
        {
            gameObject.AddComponent<WorldHealthBar>();
        }
    }

    public void TakeDamage(int amount)
    {
        if (IsDead) return;
        currentHealth -= amount;
        DamagePopup.Show(transform, amount);
        if (currentHealth <= 0) Die();
    }

    public void Heal(int amount)
    {
        if (IsDead) return;
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
    }

    void Die()
    {
        if (CompareTag("Player"))
        {
            ScreenMessage.Show("Você morreu!", Color.red, 2.5f);
        }
        else if (gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            ScreenMessage.Show("Você venceu!", new Color(0.2f, 0.8f, 0.2f), 2.5f);
        }
        Destroy(gameObject);
    }
}