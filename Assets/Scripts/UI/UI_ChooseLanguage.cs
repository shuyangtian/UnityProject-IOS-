using UnityEngine;
using UnityEngine.UI;
using System;

public class UI_ChooseLanguage : MonoBehaviour
{
    [SerializeField] private Button m_BtnConfirm;
    [SerializeField] private Button m_BtnEnglish;
    [SerializeField] private Button m_BtnDeutsch;

    private Action m_CallbackOnConfirmed;

    public void Awake()
    {
        m_BtnConfirm.onClick.AddListener(OnBtnClicked_LanguageConfirm);
        m_BtnEnglish.onClick.AddListener(OnToggleClicked_English);
        m_BtnDeutsch.onClick.AddListener(OnToggleClicked_Deutsch);
    }

    public void Show(Action onConfirmed)
    {
        Debug.Log("🟢 UI_ChooseLanguage.Show() called.");
        m_CallbackOnConfirmed = onConfirmed; // ✅ 储存回调
        gameObject.SetActive(true);
    }


    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void OnToggleClicked_English()
    {
        GameManager.IsLanguageEnglish = true;
    }

    public void OnToggleClicked_Deutsch()
    {
        GameManager.IsLanguageEnglish = false;
    }

    public void OnBtnClicked_LanguageConfirm()
    {
        Debug.Log("🟢 Language confirm button clicked.");
        Hide();

        if (m_CallbackOnConfirmed != null)
        {
            Debug.Log("🟢 Callback is not null, invoking...");
            m_CallbackOnConfirmed.Invoke();
        }
        else
        {
            Debug.LogWarning("⚠️ Callback is NULL — did Show() set it?");
        }
    }

}
