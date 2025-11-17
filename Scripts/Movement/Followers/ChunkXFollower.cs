using UnityEngine;

public class ChunkXFollower : MonoBehaviour
{
    [SerializeField] Transform _target;
    [SerializeField] int _chunksCount;
    [SerializeField] float _chunkWidth;

    private void Update()
    {
        float halfTotalWidth = _chunkWidth * _chunksCount * 0.5f;
        float distanceFromTarget = _target.position.x - transform.position.x;

        if (distanceFromTarget > halfTotalWidth)
        {
            Vector3 newPosition = transform.position;
            newPosition.x = transform.position.x + _chunkWidth * _chunksCount;
            transform.position = newPosition;
        }
    }
}
