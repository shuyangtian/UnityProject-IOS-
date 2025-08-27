using UnityEngine;

public class BeakerAnchorController : MonoBehaviour
{
    [Header("冷水底座提示")]
    [SerializeField] private GameObject coldBeakerDisk;

    [Header("热水底座提示")]
    [SerializeField] private GameObject hotBeakerDisk;

    /// <summary>
    /// 显示冷水和热水两个底座
    /// </summary>
    public void ShowBothDisks()
    {
        if (coldBeakerDisk != null) coldBeakerDisk.SetActive(true);
        if (hotBeakerDisk != null) hotBeakerDisk.SetActive(true);

        Debug.Log("✅ 显示了冷水和热水底座提示");
    }

    /// <summary>
    /// 隐藏所有底座
    /// </summary>
    public void HideAll()
    {
        if (coldBeakerDisk != null) coldBeakerDisk.SetActive(false);
        if (hotBeakerDisk != null) hotBeakerDisk.SetActive(false);

        Debug.Log("⏹ 隐藏了所有底座提示");
    }
}

