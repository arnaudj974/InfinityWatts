using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "Database", menuName = "Database/Database")]
public class Database : ScriptableObject
{
    private static Database instance;
    public static Database Instance
    {
        get
        {
            if (instance == null)
            {
                instance = Resources.Load<Database>("Database");
            }
            return instance;
        }
    }

    private static Dictionary<string, ButtonPath> buttonData = new Dictionary<string, ButtonPath>(){
    {"store", new ButtonPath("UI/Button/Store/button-store-base", "UI/Button/Store/button-store-hover", "UI/Button/Store/button-store-push")},
    {"upgrade", new ButtonPath("UI/Button/Upgrade/button-upgrade-base", "UI/Button/Upgrade/button-upgrade-hover", "UI/Button/Upgrade/button-upgrade-push")},
    {"base", new ButtonPath(new string[]{"base","hover","push"}, new string[]{"UI/Button/Base/button-background-base", "UI/Button/Base/button-background-hover","UI/Button/Base/button-background-hover"})},
    {"basewide", new ButtonPath(new string[]{"base","hover","push"}, new string[]{"UI/Button/BaseWide/button-wide-base", "UI/Button/BaseWide/button-wide-hover","UI/Button/BaseWide/button-wide-push"})}};

    private static Dictionary<string, ButtonPath> storeItemData = new Dictionary<string, ButtonPath>(){
    {"bicycle", new ButtonPath(new string[]{"base","push"}, new string[]{"UI/Button/StoreItem/Bicycle-base", "UI/Button/StoreItem/Bicycle-hover"})},
    {"biofuel", new ButtonPath(new string[]{"base","push"}, new string[]{"UI/Button/StoreItem/Biofuel-base", "UI/Button/StoreItem/Biofuel-hover"})},
    {"generator", new ButtonPath(new string[]{"base","push"}, new string[]{"UI/Button/StoreItem/Generator-base", "UI/Button/StoreItem/Generator-hover"})},
    {"hydroelectricity", new ButtonPath(new string[]{"base","push"}, new string[]{"UI/Button/StoreItem/Hydroelectricity-base", "UI/Button/StoreItem/Hydroelectricity-hover"})},
    {"nuclear", new ButtonPath(new string[]{"base","push"}, new string[]{"UI/Button/StoreItem/Nuclear-base", "UI/Button/StoreItem/Nuclear-hover"})},
    {"solar", new ButtonPath(new string[]{"base","push"}, new string[]{"UI/Button/StoreItem/Solar-base", "UI/Button/StoreItem/Solar-hover"})},
    {"windmill", new ButtonPath(new string[]{"base","push"}, new string[]{"UI/Button/StoreItem/Windmill-base", "UI/Button/StoreItem/Windmill-hover"})},
    };

    public static string GetPath(string buttonName, string state)
    {
        if (buttonData.ContainsKey(buttonName))
        {
            return buttonData[buttonName].Get(state);
        }
        else if(storeItemData.ContainsKey(buttonName) && (state == "base" || state == "push"))
        {
            return storeItemData[buttonName].Get(state);
        }else if(storeItemData.ContainsKey(buttonName) && state == "hover")
        {
            return storeItemData[buttonName].Get("base");
        }
        else
        {
            throw new System.ArgumentException("Button not found: " + buttonName);
        }
    }

}
