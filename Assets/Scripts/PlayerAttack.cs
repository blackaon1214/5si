using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    private PlayerStats stats;

    public float attackRange = 2f;
    public float attackCooldown = 1f;
    private float lastAttackTime = 0f;

    void Start()
    {
        stats = GetComponent<PlayerStats>();
    }

    void Update()
    {
        // 마우스 왼쪽 클릭 = 기본 공격
        if (Input.GetMouseButtonDown(0))
        {
            if (Time.time >= lastAttackTime + attackCooldown)
            {
                BasicAttack();
                lastAttackTime = Time.time;
            }
        }
    }

    void BasicAttack()
    {
        Debug.Log("기본 공격!");

        // 범위 안의 적 탐지
        Collider[] enemies = Physics.OverlapSphere(
            transform.position, attackRange);

        foreach (Collider enemy in enemies)
        {
            if (enemy.CompareTag("Enemy"))
            {
                EnemyStats enemyStats = enemy.GetComponent<EnemyStats>();
                if (enemyStats != null)
                {
                    float damage = stats.attack;
                    enemyStats.TakeDamage(damage);
                    Debug.Log($"{damage} 데미지!");
                }
            }
        }
    }

    // 공격 범위 시각화 (개발용)
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}