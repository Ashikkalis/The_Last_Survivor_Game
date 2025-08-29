using UnityEngine;
using UnityEngine.UI;

public class AntidoteMessageManager : MonoBehaviour
{
    public GameObject messagePanel;
    public float delayBeforeShow = 3f;

    void Start()
    {
        messagePanel.SetActive(false);
        Invoke(nameof(ShowMessage), delayBeforeShow);
    }

    void ShowMessage()
    {
        Debug.Log("Showing message after delay");
        messagePanel.SetActive(true);
    }
}
