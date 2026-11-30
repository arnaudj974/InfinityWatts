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

    public static void TriggerButtonClick(string buttonName)
    {
        OnButtonClick?.Invoke(buttonName);
    }

}

