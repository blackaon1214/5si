using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    private EnemyStats stats;
    private NavMeshAgent agent;
    private Transform player;

    [Header("AI 설정")]
    public float detectionRange = 10f;
    public float attackRange = 2f;
    public float attackCooldown = 1.5f;
    private float lastAttackTime = 0f;

    public enum EnemyState { Idle, Chase, Attack }
    public EnemyState currentState = EnemyState.Idle;

    void Start()
    {
        stats = GetComponent<EnemyStats>();
        agent = GetComponent<NavMeshAgent>();
        player = GameObject.FindWithTag("Player").transform;
    }

    void Update()
    {
        if (player == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        // 상태 결정
        if (distanceToPlayer <= attackRange)
            currentState = EnemyState.Attack;
        else if (distanceToPlayer <= detectionRange)
            currentState = EnemyState.Chase;
        else
            currentState = EnemyState.Idle;

        // 상태별 행동
        switch (currentState)
        {
            case EnemyState.Idle:
                agent.isStopped = true;
                break;

            case EnemyState.Chase:
                agent.isStopped = false;
                agent.SetDestination(player.position);
                break;

            case EnemyState.Attack:
                agent.isStopped = true;
                if (Time.time >= lastAttackTime + attackCooldown)
                {
                    AttackPlayer();
                    lastAttackTime = Time.time;
                }
                break;
        }
    }

    void AttackPlayer()
    {
        PlayerStats playerStats = player.GetComponent<PlayerStats>();
        if (playerStats != null)
        {
            playerStats.currentHp -= stats.attack;
            Debug.Log($"{stats.enemyName} 공격! 플레이어 HP: {playerStats.currentHp}");
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}