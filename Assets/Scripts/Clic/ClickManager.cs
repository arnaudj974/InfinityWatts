using UnityEngine;
using UnityEngine.InputSystem;

public class ClickManager : MonoBehaviour
{
    NewActions controls;
    InputAction attackAction;
    AttackZone attackZone;
    Camera cam;
    bool canHold;
    bool isHolding;
    public static bool InputBlocked;

    void Awake()
    {
        cam = Camera.main;
        controls = new NewActions();
        attackAction = controls.Player.Clic;
        //EnableHold();
    }
    void OnEnable()
    {
        attackAction.Enable();
        attackAction.performed += OnClicPerformed;
        attackAction.started += OnClickStarted;
        attackAction.canceled += OnClickCancelled;
    }

    void OnDisable()
    {
        attackAction.started -= OnClickStarted;
        attackAction.canceled -= OnClickCancelled;
        attackAction.performed -= OnClicPerformed;
        attackAction.Disable();
    }

    void OnClicPerformed(InputAction.CallbackContext ctx)
    {
        if (!canHold || attackZone==null) return;
        isHolding = true;
        attackZone.StartHoldClick();
    }

    void OnClickStarted(InputAction.CallbackContext ctx)
    {
        isHolding = false;
        RaycastClic();
    }

    void OnClickCancelled(InputAction.CallbackContext ctx)
    {
        AttackZone zone = attackZone;
        bool wasHolding = isHolding;
        attackZone = null;
        isHolding = false;

        if (zone == null) return;

        if (wasHolding) zone.StopHoldClick();
        else zone.SimpleClick();
    }

    bool RaycastClic()
    {
        attackZone = null;
        if (InputBlocked) return false;

        Vector2 screenPos = Pointer.current.position.ReadValue();
        if (float.IsInfinity(screenPos.x) || float.IsNaN(screenPos.x) || float.IsInfinity(screenPos.y) || float.IsNaN(screenPos.y))
            return false;
        Vector2 worldPos = cam.ScreenToWorldPoint(screenPos);
        RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero);

        if (hit.collider != null)
        {
            if (hit.collider.TryGetComponent<AttackZone>(out attackZone)) return true;
        }
        return false;
    }

    public void EnableHold()
    {
        canHold = true;
    }
}
