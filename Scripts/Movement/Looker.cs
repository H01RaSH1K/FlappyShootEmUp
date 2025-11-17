using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Looker : MonoBehaviour
{
    private Coroutine _lookingCoroutine;

    public void StartLooking(Transform lookAt)
    {
        if (_lookingCoroutine != null)
        {
            StopCoroutine(_lookingCoroutine);
            _lookingCoroutine = null;
        }

        _lookingCoroutine = StartCoroutine(LookingCoroutine(lookAt));
    }

    private IEnumerator LookingCoroutine(Transform lookAt)
    {
        while (enabled)
        {
            Vector3 lookingDirection = lookAt.position - transform.position;
            lookingDirection.z = 0;
            transform.right = lookingDirection;
            yield return null;
        }

        _lookingCoroutine = null;
    }
}
