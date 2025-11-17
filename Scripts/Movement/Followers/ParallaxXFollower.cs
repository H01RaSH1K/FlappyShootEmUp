using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParallaxXFollower : MonoBehaviour
{
    [SerializeField] private Transform _target;
    [SerializeField, Range(0f, 1f)] private float _parallaxMultiplier = 0.5f;

    private Vector3 _previousTargetPosition;

    private void Start()
    {
        _previousTargetPosition = _target.position;
    }

    private void LateUpdate()
    {
        Vector3 delta = _target.position - _previousTargetPosition;
        transform.position += new Vector3(delta.x * _parallaxMultiplier, delta.y * _parallaxMultiplier, 0f);
        _previousTargetPosition = _target.position;
    }
}
