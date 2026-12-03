using System.Collections;
using UnityEngine;

public class MenuInGame : MonoBehaviour
{
    GameObject panelAmelio;
    GameObject panelStore;
    bool isAmelioOpen=true;
    bool isStoreOpen = true;
    void Start()
    {
        panelAmelio = GameObject.FindGameObjectWithTag("Panelamelio");
        panelStore = GameObject.FindGameObjectWithTag("StoreMenu");
        ButtonEventManager.OnButtonMenuClick += OnClickUpgrade;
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
        if(isStoreOpen && isAmelioOpen) StoreMenu();
    }

    void StoreMenu()
    {
        isStoreOpen = !isStoreOpen;
        panelStore.SetActive(isStoreOpen);
        ClickManager.InputBlocked = isStoreOpen;
        if(isAmelioOpen && isStoreOpen) Panel();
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
