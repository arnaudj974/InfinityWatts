using UnityEngine;
using System.Collections.Generic;

public class ButtonPath
{
    public Dictionary<string, string> stateAndPathRescource = new Dictionary<string, string>();

    public ButtonPath(string basePath, string hoverPath, string pushPath)
    {
        stateAndPathRescource.Add("base", basePath);
        stateAndPathRescource.Add("hover", hoverPath);
        stateAndPathRescource.Add("push", pushPath);
    }
    public ButtonPath(string[] nameStates, string[] paths)
    {
        for (int i = 0; i < nameStates.Length; i++)
        {
            stateAndPathRescource.Add(nameStates[i], paths[i]);
        }
    }
    public void Set(string state, string path)
    {
        stateAndPathRescource.Add(state, path);
    }
    public string Get(string state)
    {
        return stateAndPathRescource[state];
    }
}
