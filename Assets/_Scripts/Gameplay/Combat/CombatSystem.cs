using UnityEngine;
using System;

public class CombatSystem : MonoBehaviour
{
    public static CombatSystem Instance { get; private set; }

    #region Combat Stats
    [Header("Combat Stats")]
    [SerializeField] private int baseAttackDamage = 10;
    [SerializeField] private float attackCooldown = 1f;

    private float lastAttackTime;
    #endregion

    #region Events
    public event Action<Enemy, int> OnEnemyDamaged;
    public event Action<Enemy> OnEnemyKilled;
    public event Action<int> OnPlayerDamaged;
    #endregion

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void DealDamageToEnemy(Enemy enemy, int damage)
    {
        if (enemy == null)
            return;

        enemy.TakeDamage(damage);
        OnEnemyDamaged?.Invoke(enemy, damage);

        if (enemy.IsDead)
        {
            OnEnemyKilled?.Invoke(enemy);

            if (QuestManager.Instance != null)
            {
                QuestManager.Instance.OnEnemyKilled(enemy.EnemyType);
            }
        }
    }

    public void DealDamageToPlayer(int damage)
    {
        OnPlayerDamaged?.Invoke(damage);
        Debug.Log($"Player took {damage} damage");

        // TODO: Implement player health system
    }

    public bool CanAttack()
    {
        return Time.time - lastAttackTime >= attackCooldown;
    }

    public void RegisterAttack()
    {
        lastAttackTime = Time.time;
    }

    public int GetAttackDamage()
    {
        return baseAttackDamage;
    }
}