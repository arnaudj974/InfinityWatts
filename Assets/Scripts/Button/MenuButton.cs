using UnityEngine;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class MenuButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    private string type;
    private RawImage rawImage;
    private float scale = 2.5f;

    void Start()
    {
        type = gameObject.tag.ToLower();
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
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        rawImage.texture = Resources.Load<Texture2D>(Database.GetPath(type, "base"));
    }

}
