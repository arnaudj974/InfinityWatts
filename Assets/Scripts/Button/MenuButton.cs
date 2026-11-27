using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MenuButton : MonoBehaviour
{
    RawImage rawImage;
    Dictionary<string,string> pathResource = new Dictionary<string, string>()
    {
        {"base", "Resources/UI/Button/Store/button-store-base"},
        {"hover", "Resources/UI/Button/Store/button-store-hover"},
        {"push", "Resources/UI/Button/Store/button-store-push"}
    };
    void Start()
    {
        rawImage = GetComponent<RawImage>();
        rawImage.texture = Resources.Load<Texture2D>(pathResource["base"]);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
