using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour, IPoolObject<Bullet>, IDestructor
{
    [SerializeField] private float _lifeTime;
    [SerializeField] private float _speed;
    [SerializeField] private float _radius;
    [SerializeField] private LayerMask _targetLayerMask;

    private Rigidbody2D _rigidbody;
    private Coroutine _flyAndHitCoroutine;
    private WaitForFixedUpdate _waitForFixedUpdate;

    public event Action<Bullet> Expired;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _waitForFixedUpdate = new WaitForFixedUpdate();
    }

    public void Initialize(Vector3 position, Quaternion rotation) 
    {
        transform.position = position;
        transform.rotation = rotation;

        if (_flyAndHitCoroutine != null)
            StopCoroutine(_flyAndHitCoroutine);

        _flyAndHitCoroutine = StartCoroutine(FlyAndHitCoroutine());
    }

    private IEnumerator FlyAndHitCoroutine()
    {
        float timeToLive = _lifeTime;

        while (timeToLive > 0)
        {
            _rigidbody.velocity = transform.right * _speed;
            Destructible destructible = GetHit();

            if (destructible != null)
            {
                destructible.Destruct(this);
                break;
            }

            timeToLive -= Time.fixedDeltaTime;
            yield return _waitForFixedUpdate;
        }

        _flyAndHitCoroutine = null;
        Expired?.Invoke(this);
    }

    private Destructible GetHit()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, _radius, _targetLayerMask);

        foreach (Collider2D collider in colliders)
        {
            Destructible destructible;

            if (collider.TryGetComponent(out destructible))
                return destructible;
        }

        return null;
    }
}
