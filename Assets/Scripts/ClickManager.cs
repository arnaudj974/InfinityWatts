using UnityEngine;
using UnityEngine.InputSystem;

public class ClickManager : MonoBehaviour
{
    NewActions controls;
    InputAction attackAction;
    AttackZone attackZone;
    bool canHold;

    void Awake()
    {
        controls = new NewActions();
        attackAction = controls.Player.Clic;
        attackZone = FindFirstObjectByType<AttackZone>();
        //EnableHold();
    }
    void OnEnable()
    {
        attackAction.Enable();
        attackAction.performed += OnClicPerformed;
    }

    public void EnableHold()
    {
        canHold = true;
        attackAction.started += OnClickStarted;
        attackAction.canceled += OnClickCancelled;
    }

    void OnDisable()
    {
        if (canHold)
        {
            attackAction.started -= OnClickStarted;
            attackAction.canceled -= OnClickCancelled;
        }
        attackAction.performed -= OnClicPerformed;
        attackAction.Disable();
    }

    void OnClicPerformed(InputAction.CallbackContext ctx)
    {
        attackZone.Click(Pointer.current.position.ReadValue());
    }

    void OnClickStarted(InputAction.CallbackContext ctx)
    {
        attackZone.isHold = true;
    }

    void OnClickCancelled(InputAction.CallbackContext ctx)
    {
        attackZone.isHold = false;
    }
}
