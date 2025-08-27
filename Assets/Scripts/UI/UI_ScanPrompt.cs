using UnityEngine;
using UnityEngine.UI;

public class UI_ScanPrompt : MonoBehaviour
{
    [SerializeField] private Button m_BtnStartScan;

    private System.Action m_CallbackOnStartScan;

    public void Show(System.Action onStartScan)
    {
        m_CallbackOnStartScan = onStartScan;
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    private void Awake()
    {
        if (m_BtnStartScan != null)
        {
            m_BtnStartScan.onClick.AddListener(onStartScanClicked);
        }
    }

    private void onStartScanClicked()
    {
        Hide();
        m_CallbackOnStartScan?.Invoke();
    }
}
