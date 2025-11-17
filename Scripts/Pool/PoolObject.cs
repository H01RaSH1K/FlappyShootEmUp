using System;
using UnityEngine;

public interface IPoolObject<T> where T : IPoolObject<T>
{
    public event Action<T> Expired;
}
