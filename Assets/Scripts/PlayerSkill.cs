using UnityEngine;

public class PlayerSkill : MonoBehaviour
{
    private PlayerStats stats;

    [Header("스킬 쿨타임")]
    public float skill1Cooldown = 5f;
    public float skill2Cooldown = 8f;
    public float ultimateCooldown = 30f;

    private float skill1Timer = 0f;
    private float skill2Timer = 0f;
    private float ultimateTimer = 0f;

    void Start()
    {
        stats = GetComponent<PlayerStats>();
    }

    void Update()
    {
        // 쿨타임 감소
        if (skill1Timer > 0) skill1Timer -= Time.deltaTime;
        if (skill2Timer > 0) skill2Timer -= Time.deltaTime;
        if (ultimateTimer > 0) ultimateTimer -= Time.deltaTime;

        // Q = 스킬1
        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (!stats.skill1Unlocked)
                Debug.Log("스킬1은 5레벨에 해금됩니다!");
            else if (skill1Timer > 0)
                Debug.Log($"스킬1 쿨타임: {skill1Timer:F1}초");
            else
            {
                UseSkill1();
                skill1Timer = skill1Cooldown;
            }
        }

        // E = 스킬2
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (!stats.skill2Unlocked)
                Debug.Log("스킬2는 10레벨에 해금됩니다!");
            else if (skill2Timer > 0)
                Debug.Log($"스킬2 쿨타임: {skill2Timer:F1}초");
            else
            {
                UseSkill2();
                skill2Timer = skill2Cooldown;
            }
        }

        // X = 궁극기
        if (Input.GetKeyDown(KeyCode.X))
        {
            if (!stats.ultimateUnlocked)
                Debug.Log("궁극기는 20레벨에 해금됩니다!");
            else if (ultimateTimer > 0)
                Debug.Log($"궁극기 쿨타임: {ultimateTimer:F1}초");
            else
            {
                UseUltimate();
                ultimateTimer = ultimateCooldown;
            }
        }
    }

    void UseSkill1()
    {
        Debug.Log("스킬1 사용!");
        // 범위 공격
        Collider[] enemies = Physics.OverlapSphere(transform.position, 4f);
        foreach (Collider enemy in enemies)
        {
            if (enemy.CompareTag("Enemy"))
            {
                EnemyStats e = enemy.GetComponent<EnemyStats>();
                if (e != null) e.TakeDamage(stats.attack * 1.5f);
            }
        }
    }

    void UseSkill2()
    {
        Debug.Log("스킬2 사용!");
        // 강력한 단일 공격
        Collider[] enemies = Physics.OverlapSphere(transform.position, 3f);
        foreach (Collider enemy in enemies)
        {
            if (enemy.CompareTag("Enemy"))
            {
                EnemyStats e = enemy.GetComponent<EnemyStats>();
                if (e != null) e.TakeDamage(stats.attack * 2.5f);
            }
        }
    }

    void UseUltimate()
    {
        Debug.Log("궁극기 사용!");
        // 광역 대폭발
        Collider[] enemies = Physics.OverlapSphere(transform.position, 8f);
        foreach (Collider enemy in enemies)
        {
            if (enemy.CompareTag("Enemy"))
            {
                EnemyStats e = enemy.GetComponent<EnemyStats>();
                if (e != null) e.TakeDamage(stats.attack * 5f);
            }
        }
    }
}