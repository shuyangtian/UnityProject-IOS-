using UnityEngine;

public class UI_InfoPanelBase : MonoBehaviour
{
    public virtual void show()
    {
        gameObject.SetActive(true);
    }

    public virtual void hide()
    {
        gameObject.SetActive(false);
    }
}

