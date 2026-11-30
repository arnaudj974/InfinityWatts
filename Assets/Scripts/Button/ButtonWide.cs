using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
public class ButtonWide : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
{
    private string type;
    private Image rawImage;
    private TextMeshProUGUI textMeshPro;
    private Button button;
    private float scale = 1f;

    void Start()
    {
        type = gameObject.tag.ToLower();
        transform.localScale = scale * Vector3.one;
        
        rawImage = GetComponent<Image>();
        button = GetComponent<Button>();

        textMeshPro = transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        rawImage.sprite = Resources.Load<Sprite>(Database.GetPath(type, "base"));
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if(button.interactable == false)
        {
            return;
        }
        rawImage.sprite = Resources.Load<Sprite>(Database.GetPath(type, "hover"));
        textMeshPro.color = Color.white;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        rawImage.sprite = Resources.Load<Sprite>(Database.GetPath(type, "base"));
        textMeshPro.color = Color.black;
    }

    public void OnPointerDown(PointerEventData eventData)
    {  
        if(button.interactable == false)
        {
            return;
        }
        rawImage.sprite = Resources.Load<Sprite>(Database.GetPath(type, "push"));
        textMeshPro.color = Color.white;
    }

}
