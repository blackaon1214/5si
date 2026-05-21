using UnityEngine;

public class EnemyStats : MonoBehaviour
{
    [Header("몬스터 정보")]
    public string enemyName = "슬라임";
    public float maxHp = 100f;
    public float currentHp;
    public float attack = 10f;
    public int expReward = 10;

    void Start()
    {
        currentHp = maxHp;
    }

    public void TakeDamage(float damage)
    {
        currentHp -= damage;
        Debug.Log($"{enemyName} HP: {currentHp}");

        if (currentHp <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log($"{enemyName} 처치!");
        // EXP 지급
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            PlayerStats playerStats = player.GetComponent<PlayerStats>();
            playerStats.GainExp(expReward);
        }
        if (StageManager.instance != null)
    StageManager.instance.EnemyKilled();
        Destroy(gameObject);
    }
}