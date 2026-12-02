using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    [SerializeField] private GameObject helpPanel;

    private void Awake()
    {
        helpPanel.SetActive(false);
    }

    public void ToggleHelpPanel()
    {
        bool isActive = helpPanel.activeSelf;
        helpPanel.SetActive(!isActive);
    }
}
