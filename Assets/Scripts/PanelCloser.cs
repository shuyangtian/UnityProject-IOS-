using UnityEngine;
using System.Collections;

public class PanelCloser : MonoBehaviour
{
    [SerializeField] private GameObject panelToClose;

    public void ClosePanel()
    {
        Debug.Log("✅ Button Clicked");
        StartCoroutine(DelayedClose());
    }

    private IEnumerator DelayedClose()
    {
        yield return new WaitForEndOfFrame(); // 或 WaitForSeconds(0.1f);
        panelToClose.SetActive(false);
        Debug.Log("✅ Panel Closed");
    }
}

