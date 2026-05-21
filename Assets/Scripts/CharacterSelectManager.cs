using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class CharacterSelectManager : MonoBehaviour
{
    public string[] classNames = {
        "김가언", "김민", "김대언", "김민재",
        "김성우", "이시훈", "이준우", "어성",
        "박건호", "이건우", "이승훈"
    };

    public GameObject buttonPrefab;
    public Transform buttonParent;

    void Start()
    {
        int cols = 4;
        float btnWidth = 160f;
        float btnHeight = 60f;
        float spacingX = 20f;
        float spacingY = 20f;

        for (int i = 0; i < classNames.Length; i++)
        {
            int col = i % cols;
            int row = i / cols;

            float x = -300f + col * (btnWidth + spacingX);
            float y = 100f - row * (btnHeight + spacingY);

            GameObject btn = Instantiate(buttonPrefab, buttonParent);
            RectTransform rect = btn.GetComponent<RectTransform>();
            rect.anchoredPosition = new Vector2(x, y);
            rect.sizeDelta = new Vector2(btnWidth, btnHeight);

            btn.GetComponentInChildren<TextMeshProUGUI>().text = classNames[i];

            string name = classNames[i];
            btn.GetComponent<Button>().onClick.AddListener(() =>
            {
                PlayerPrefs.SetString("SelectedClass", name);
                SceneManager.LoadScene("SampleScene");
            });
        }
    }
}