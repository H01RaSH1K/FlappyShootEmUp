using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class DeathZone : MonoBehaviour, IDestructor
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        Destructible destructible;

        if (other.TryGetComponent(out destructible))
            destructible.Destruct(this);
    }
}
