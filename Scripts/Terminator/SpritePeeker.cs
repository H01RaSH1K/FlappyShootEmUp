using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class SpritePeeker : MonoBehaviour
{
    [SerializeField] private float _peekTime;

    private SpriteRenderer _spriteRenderer;
    private WaitForSeconds _waitForHide;
    private Coroutine _peekingCoroutine;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _waitForHide = new WaitForSeconds(_peekTime);
        _spriteRenderer.enabled = false;
    }

    public void Peek()
    {
        if (_peekingCoroutine != null) 
            StopCoroutine(_peekingCoroutine);

        _peekingCoroutine = StartCoroutine(PeekingCoroutine());
    }

    private IEnumerator PeekingCoroutine()
    {
        _spriteRenderer.enabled = true;
        yield return _waitForHide;
        _spriteRenderer.enabled = false;
        _peekingCoroutine = null;
    }
}
