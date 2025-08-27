using UnityEngine;

public class LanguageSwitcher : MonoBehaviour
{
    public void ToggleLanguage()
    {
        GameManager.IsLanguageEnglish = !GameManager.IsLanguageEnglish;
    }

    public void SetEnglish() { GameManager.IsLanguageEnglish = true; }
    public void SetDeutsch() { GameManager.IsLanguageEnglish = false; }
}
