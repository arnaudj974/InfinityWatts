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
        buttonAmelio = GameObject.FindGameObjectWithTag("Buttonamelio").GetComponent<Button>();
        if (buttonAmelio != null) buttonAmelio.onClick.AddListener(Panel);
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
}
