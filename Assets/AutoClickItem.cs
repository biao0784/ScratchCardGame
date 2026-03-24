using UnityEngine;
using System.Collections;

public class AutoClickItem : MonoBehaviour
{
    public float duration = 5f;
    public float clickInterval = 0.2f;

    bool isRunning = false;

    public void UseItem()
    {
        if (!isRunning)
        {
            StartCoroutine(AutoClick());
        }
    }

    IEnumerator AutoClick()
    {
        isRunning = true;

        float timer = 0f;

        while (timer < duration)
        {
            AutoClickAction();

            yield return new WaitForSeconds(clickInterval);

            timer += clickInterval;
        }

        isRunning = false;
    }

    void AutoClickAction()
    {
        Debug.Log("Auto Click");
    }
}