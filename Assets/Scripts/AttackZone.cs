using UnityEngine;

public class AttackZone : MonoBehaviour
{
    Camera cam;
    TxtElec txtElec;
    public bool isHold;
    float delai;
    float mult;

    void Start()
    {
        cam = Camera.main;
        txtElec = FindFirstObjectByType<TxtElec>();
    }

    void Update()
    {
        if (isHold)
        {
            txtElec.AddShow();
        }
    }
    public void Click(Vector2 screenPos)
    {
        Vector2 worldPos = cam.ScreenToWorldPoint(screenPos);
        RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero);

        if (hit.collider != null)
        {
            if (hit.collider.gameObject.CompareTag("AttackZone"))
            {
                txtElec.AddShow();
            }
        }
    }

}
