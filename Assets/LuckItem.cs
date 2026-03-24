using UnityEngine;
using System.Collections;
using TMPro;

public class LuckItem : MonoBehaviour
{
    public int level = 1;
    public float baseLuck = 0.2f;
    public float duration = 10f;

    public int upgradeCost = 50;

    public TextMeshProUGUI upgradeText;

    private bool isRunning = false;

    void Start()
    {
        UpdateUI();
    }

    float GetLuckBonus()
    {
        return baseLuck * level;
    }

    public void UseItem()
    {
        if (!isRunning)
        {
            StartCoroutine(LuckBoost());
        }
    }

    IEnumerator LuckBoost()
    {
        isRunning = true;

        float bonus = GetLuckBonus();
        GameManager.instance.luck += bonus;

        yield return new WaitForSeconds(duration);

        GameManager.instance.luck -= bonus;

        isRunning = false;
    }

    public void Upgrade()
    {
        if (GameManager.instance.money >= upgradeCost)
        {
            GameManager.instance.money -= upgradeCost;

            level++;
            upgradeCost *= 2;

            UpdateUI();
        }
        else
        {
            Debug.Log("Not enough money");
        }
    }

    void UpdateUI()
    {
        if (upgradeText != null)
        {
            upgradeText.text = "Luck Lv." + level + "\nCost: " + upgradeCost;
        }
    }
}