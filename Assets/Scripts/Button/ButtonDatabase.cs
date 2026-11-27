using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "ButtonDatabase", menuName = "Database/Button")]
public class ButtonDatabase : ScriptableObject
{
    private static ButtonDatabase instance;
    public static ButtonDatabase Instance
    {
        get
        {
            if (instance == null)
            {
                instance = Resources.Load<ButtonDatabase>("ButtonDatabase");
            }
            return instance;
        }
    }

    private static Dictionary<string, ButtonPath> buttonData = new Dictionary<string, ButtonPath>(){
    {"store", new ButtonPath("UI/Button/Store/button-store-base", "UI/Button/Store/button-store-hover", "UI/Button/Store/button-store-push")},
    {"upgrade", new ButtonPath("UI/Button/Upgrade/button-upgrade-base", "UI/Button/Upgrade/button-upgrade-hover", "UI/Button/Upgrade/button-upgrade-push")},
    {"base", new ButtonPath(new string[]{"base","hover"}, new string[]{"UI/Button/Base/button-base-base", "UI/Button/Base/button-base-hover"})},
    {"bicycle", new ButtonPath(new string[]{"base","hover"}, new string[]{"UI/Button/StoreItem/button-Bicycle-base", "UI/Button/StoreItem/button-Bicycle-hover"})},
    {"biofuel", new ButtonPath(new string[]{"base","hover"}, new string[]{"UI/Button/StoreItem/button-Biofuel-base", "UI/Button/StoreItem/button-Biofuel-hover"})},
    {"generator", new ButtonPath(new string[]{"base","hover"}, new string[]{"UI/Button/StoreItem/button-Generator-base", "UI/Button/StoreItem/button-Generator-hover"})},
    {"hydroelectricity", new ButtonPath(new string[]{"base","hover"}, new string[]{"UI/Button/StoreItem/button-Hydroelectricity-base", "UI/Button/StoreItem/button-Hydroelectricity-hover"})},
    {"Nuclear", new ButtonPath(new string[]{"base","hover"}, new string[]{"UI/Button/StoreItem/button-Nuclear-base", "UI/Button/StoreItem/button-Nuclear-hover"})},
    {"solar", new ButtonPath(new string[]{"base","hover"}, new string[]{"UI/Button/StoreItem/button-Solar-base", "UI/Button/StoreItem/button-Solar-hover"})},
    {"windmill", new ButtonPath(new string[]{"base","hover"}, new string[]{"UI/Button/StoreItem/button-Windmill-base", "UI/Button/StoreItem/button-Windmill-hover"})},
    };

    public static string GetPath(string buttonName, string state)
    {
        return buttonData[buttonName].Get(state);
    }
}
