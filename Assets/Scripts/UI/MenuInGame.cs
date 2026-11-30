using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MenuInGame : MonoBehaviour
{
    GameObject panelAmelio;
    Button buttonAmelio;
    bool isAmelioOpen=true;
    void Start()
    {
        panelAmelio = GameObject.FindGameObjectWithTag("Panelamelio");
        buttonAmelio = GameObject.FindGameObjectWithTag("Upgrade").GetComponent<Button>();
        ButtonEventManager.OnButtonClick += OnClickUpgrade;
        //if (buttonAmelio != null) buttonAmelio.onClick.AddListener(Panel);
        StartCoroutine(PanelOnStart());
    }

    IEnumerator PanelOnStart()
    {
        yield return null;
        Panel();
    }
    void Panel()
    {
        panelAmelio.SetActive(!isAmelioOpen);
        isAmelioOpen = !isAmelioOpen;
        ClickManager.InputBlocked = isAmelioOpen;
    }
    void OnClickUpgrade(string buttonName)
    {
        if (buttonName == "upgrade")
        {
            Panel();
        }
    }
    private void OnDisable()
    {
        ButtonEventManager.OnButtonClick -= OnClickUpgrade;
    }
}
