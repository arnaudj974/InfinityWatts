using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MenuInGame : MonoBehaviour
{
    GameObject panelAmelio;
    GameObject panelStore;
    Button buttonAmelio;
    bool isAmelioOpen=true;
    bool isStoreOpen = true;
    void Start()
    {
        panelAmelio = GameObject.FindGameObjectWithTag("Panelamelio");
        panelStore = GameObject.FindGameObjectWithTag("StoreMenu");
        //buttonAmelio = GameObject.FindGameObjectWithTag("Upgrade").GetComponent<Button>();
        ButtonEventManager.OnButtonMenuClick += OnClickUpgrade;
        //if (buttonAmelio != null) buttonAmelio.onClick.AddListener(Panel);
        StartCoroutine(PanelOnStart());
    }

    IEnumerator PanelOnStart()
    {
        yield return null;
        Panel();
        StoreMenu();
    }
    void Panel()
    {
        panelAmelio.SetActive(!isAmelioOpen);
        isAmelioOpen = !isAmelioOpen;
        ClickManager.InputBlocked = isAmelioOpen;
    }

    void StoreMenu()
    {
        isStoreOpen = !isStoreOpen;
        panelStore.SetActive(isStoreOpen);
        ClickManager.InputBlocked = isStoreOpen;
    }
    void OnClickUpgrade(string buttonName)
    {
        if (buttonName == "upgrade")
        {
            Panel();
        }else if (buttonName == "store")
        {
            StoreMenu();
        }
    }
    private void OnDisable()
    {
        ButtonEventManager.OnButtonMenuClick -= OnClickUpgrade;
    }
}
