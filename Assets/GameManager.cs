using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int money = 0;
    public float luck = 0f;

    public TextMeshProUGUI luckText;

    void Awake()
    {
        instance = this;
    }

    void Update()
    {
        if (luckText != null)
        {
            luckText.text = "Luck: +" + (luck * 100).ToString("F0") + "%";
        }
    }
}