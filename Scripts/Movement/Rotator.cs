using System.Collections;
using UnityEngine;

public class Rotator : MonoBehaviour
{
    [SerializeField] private float _minRotationZ;
    [SerializeField] private float _maxRotationZ;
    [SerializeField] private float _rotationSpeed;

    private Quaternion _minRotation;
    private Quaternion _maxRotation;
    private Coroutine _rotatingCoroutine;

    private void Awake()
    {
        _minRotation = Quaternion.Euler(0, 0, _minRotationZ);
        _maxRotation = Quaternion.Euler(0, 0, _maxRotationZ);

        _rotatingCoroutine = StartCoroutine(RotatingToMinCoroutine());
    }

    public void RotateToMax()
    {
        transform.rotation = _maxRotation;

        if (_rotatingCoroutine == null)
            _rotatingCoroutine = StartCoroutine(RotatingToMinCoroutine());
    }

    private IEnumerator RotatingToMinCoroutine()
    {
        while (transform.rotation.z > _minRotation.z)
        {
            yield return null;
            transform.rotation = Quaternion.Lerp(transform.rotation, _minRotation, _rotationSpeed * Time.deltaTime);
        }

        _rotatingCoroutine = null;
    }
}
