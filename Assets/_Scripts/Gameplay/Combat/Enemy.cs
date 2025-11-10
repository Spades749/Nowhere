using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Enemy Stats")]
    [SerializeField] private string enemyType = "Hostile Creature";
    [SerializeField] private int maxHealth = 50;
    [SerializeField] private int attackDamage = 5;
    [SerializeField] private float moveSpeed = 2f;

    private int currentHealth;
    private bool isDead = false;

    public string EnemyType => enemyType;
    public bool IsDead => isDead;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        currentHealth -= damage;
        Debug.Log($"{enemyType} took {damage} damage. Health: {currentHealth}/{maxHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        isDead = true;
        Debug.Log($"{enemyType} has been defeated!");

        // TODO: Play death animation
        // TODO: Drop loot

        Destroy(gameObject, 0.5f);
    }

    public void Attack(Transform target)
    {
        if (CombatSystem.Instance != null)
        {
            CombatSystem.Instance.DealDamageToPlayer(attackDamage);
        }
    }
}