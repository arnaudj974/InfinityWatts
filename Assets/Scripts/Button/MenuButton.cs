using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class MenuButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
{
    private string type;
    private RawImage rawImage;
    private float scale = 1.25f;

    void Start()
    {
        type = gameObject.tag.ToLower();
        if(type == "upgrade" || type == "store")
        {
            scale = 3f;
        }
        else
        {
            scale = 1f;
        }
        transform.localScale = scale * Vector3.one;
        rawImage = GetComponent<RawImage>();
        rawImage.texture = Resources.Load<Texture2D>(Database.GetPath(type, "base"));
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        rawImage.texture = Resources.Load<Texture2D>(Database.GetPath(type, "hover"));
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        rawImage.texture = Resources.Load<Texture2D>(Database.GetPath(type, "base"));
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        rawImage.texture = Resources.Load<Texture2D>(Database.GetPath(type, "push"));
        if(type == "upgrade" || type == "store")
        {
            ButtonEventManager.TriggerButtonMenuClick(type);
        }
        else
        {
            ButtonEventManager.TriggerButtonClick(type);
        }
    }

}
