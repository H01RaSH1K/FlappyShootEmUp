using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Destructible : MonoBehaviour
{
    public IDestructor LastDestructor { get; private set; }

    public event Action<Destructible> Destructed;

    private void OnEnable()
    {
        LastDestructor = null;
    }

    public void Destruct(IDestructor destructor)
    {
        LastDestructor = destructor;
        Destructed?.Invoke(this);
    }
}
