using UnityEngine;
using TMPro;

public class LanguageTextSetter : MonoBehaviour
{
    [SerializeField] private TMP_Text m_Text;

    // ✅ Inspector 里可以直接输入多行（回车换行）
    [SerializeField, TextArea] private string m_strEnglishVersion = "";
    [SerializeField, TextArea] private string m_strDeutschVersion = "";

    private void OnEnable()
    {
        GameManager.OnLanguageChanged += Refresh;
        Refresh(); // 激活时刷新一次
    }

    private void OnDisable()
    {
        GameManager.OnLanguageChanged -= Refresh;
    }

    private void Refresh()
    {
        if (!m_Text) return;
        m_Text.SetText(GameManager.IsLanguageEnglish ? m_strEnglishVersion : m_strDeutschVersion);
    }
}
