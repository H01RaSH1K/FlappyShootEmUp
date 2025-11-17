using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.EventSystems.PointerEventData;

public class InputListener : MonoBehaviour
{
    public event Action JumpButtonPressed;
    public event Action ShootButtonPressed;

    private void Update()
    {
        if (Input.GetButtonDown(InputButtons.Jump))
            JumpButtonPressed?.Invoke();

        if (Input.GetButtonDown(InputButtons.Shoot))
            ShootButtonPressed?.Invoke();
    }
}
