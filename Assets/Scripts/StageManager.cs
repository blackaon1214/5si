using UnityEngine;

public class StageManager : MonoBehaviour
{
    public static StageManager instance;

    public int totalEnemies = 0;
    public int killedEnemies = 0;

    void Awake()
    {
        if (instance == null)
            instance = this;

        // 씬에 있는 모든 적 카운트
        totalEnemies = FindObjectsOfType<EnemyStats>().Length;
    }

    public void EnemyKilled()
    {
        killedEnemies++;
        Debug.Log($"처치: {killedEnemies}/{totalEnemies}");

        if (killedEnemies >= totalEnemies)
        {
            GameManager.instance.StageClear();
        }
    }
}