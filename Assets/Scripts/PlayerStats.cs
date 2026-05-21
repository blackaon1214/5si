using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("직업 정보")]
    public string className = "김가언";

    [Header("기본 스탯")]
    public int level = 1;
    public int exp = 0;
    public int expToNextLevel = 100;

    public float maxHp = 800f;
    public float currentHp;
    public float attack = 120f;
    public float defense = 60f;
    public float speed = 6f;

    [Header("스킬 해금")]
    public bool skill1Unlocked = false;
    public bool skill2Unlocked = false;
    public bool ultimateUnlocked = false;

    void Start()
    {
        currentHp = maxHp;
    }
    void Update()
{
    if (currentHp <= 0)
    {
        currentHp = 0;
        GameManager.instance.GameOver();
    }
}

    public void GainExp(int amount)
    {
        exp += amount;
        Debug.Log($"EXP 획득! 현재 EXP: {exp}");

        if (exp >= expToNextLevel)
        {
            LevelUp();
        }
    }

    void LevelUp()
    {
        level++;
        exp = 0;
        expToNextLevel = level * 100;

        // 스탯 증가
        maxHp += 50f;
        currentHp = maxHp;
        attack += 10f;
        defense += 5f;
        speed += 0.1f;

        // 스킬 해금
        if (level >= 5) skill1Unlocked = true;
        if (level >= 10) skill2Unlocked = true;
        if (level >= 20) ultimateUnlocked = true;

        Debug.Log($"레벨업! 현재 레벨: {level}");
    }
}