using UnityEngine;

[CreateAssetMenu(fileName = "ButtonEventManager", menuName = "EventManager/Button")]
public class ButtonEventManager : ScriptableObject
{
    private static ButtonEventManager instance;
    public static ButtonEventManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = Resources.Load<ButtonEventManager>("ButtonEventManager");
            }
            return instance;
        }
    }

    public delegate void ButtonEventHandler(string buttonName);
    public static event ButtonEventHandler OnButtonClick;

    public delegate void ButtonMenuHandler(string buttonName);
    public static event ButtonMenuHandler OnButtonMenuClick;

    public static void TriggerButtonClick(string buttonName)
    {
        if (buttonName == "upgrade" || buttonName == "store")
        {
            return; // Ignore "upgrade" and "store" button clicks
        }
        OnButtonClick?.Invoke(buttonName);
    }

    public static void TriggerButtonMenuClick(string buttonName)
    {
        OnButtonMenuClick?.Invoke(buttonName);
    }

}

