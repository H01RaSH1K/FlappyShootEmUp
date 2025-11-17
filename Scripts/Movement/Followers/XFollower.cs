using UnityEngine;

public class XFollower : MonoBehaviour
{
    [SerializeField] private Transform _target;
    [SerializeField] private float _xOffset;

    private void Update()
    {
        Vector3 newPosition = transform.position;
        newPosition.x = _target.position.x + _xOffset;
        transform.position = newPosition;
    }
}
