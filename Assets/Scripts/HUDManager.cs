using UnityEngine;
using UnityEngine.UI;

public class HUDManager : MonoBehaviour
{
    [Header("UI 연결")]
    public Slider hpBar;
    public Slider expBar;

    private PlayerStats playerStats;

    void Start()
    {
        playerStats = GameObject.FindWithTag("Player")
                                .GetComponent<PlayerStats>();
    }

    void Update()
    {
        if (playerStats == null) return;

        // HP바 업데이트
        hpBar.value = playerStats.currentHp / playerStats.maxHp;

        // EXP바 업데이트
        expBar.value = (float)playerStats.exp / playerStats.expToNextLevel;
    }
}