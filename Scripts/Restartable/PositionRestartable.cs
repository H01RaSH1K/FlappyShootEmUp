using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PositionRestartable : Restartable
{
    private Vector3 _startPosition;
    private Vector3 _startScale;
    private Quaternion _startRotation;

    public override void Restart()
    {
        transform.position = _startPosition;
        transform.localScale = _startScale;
        transform.rotation = _startRotation;
    }

    private void Start()
    {
        _startPosition = transform.position;
        _startScale = transform.localScale;
        _startRotation = transform.rotation;
    }
}
