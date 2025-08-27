using UnityEngine;
using TMPro;

public class InputFieldSubmit : MonoBehaviour
{
    public TMP_InputField inputField;
    public TMP_Text outputText;

    void Update()
    {
        // 回车键提交输入
        if (inputField.isFocused && Input.GetKeyDown(KeyCode.Return))
        {
            string userText = inputField.text;
            Debug.Log("用户输入：" + userText);

            if (outputText != null)
            {
                outputText.text = "你输入了: " + userText;
            }

            inputField.text = ""; // 清空
            inputField.ActivateInputField(); // 保持聚焦
        }
    }
}

