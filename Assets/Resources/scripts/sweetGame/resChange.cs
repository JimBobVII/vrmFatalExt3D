using UnityEngine;
using Unity.VisualScripting;
using UnityEngine.UI;

public class resChange : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var HDBtn = transform.GetChild(0).AddComponent<Button>();
        HDBtn.onClick.AddListener(() => Screen.SetResolution(1280, 720, false));
        var FHDBtn = transform.GetChild(1).AddComponent<Button>();
        FHDBtn.onClick.AddListener(() => Screen.SetResolution(1920, 1080, false));
        var QHDBtn = transform.GetChild(2).AddComponent<Button>();
        QHDBtn.onClick.AddListener(() => Screen.SetResolution(2560, 1440, false));
        var UHDBtn = transform.GetChild(3).AddComponent<Button>();
        UHDBtn.onClick.AddListener(() => Screen.SetResolution(3840, 2160, false));
    }

    // Update is called once per frame
    void Update()
    {

    }
}
