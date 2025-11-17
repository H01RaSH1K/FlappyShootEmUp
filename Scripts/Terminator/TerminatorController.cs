using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Jumper))]
[RequireComponent(typeof(Rotator))]
[RequireComponent(typeof(Mover))]
public class TerminatorController : MonoBehaviour
{
    [SerializeField] private InputListener _inputListener;
    [SerializeField] private SpritePeeker _engineFlameSpritePeeker;
    [SerializeField] private CooldownShooter _shooter;

    private Jumper _jumper;
    private Rotator _rotator;

    private void Awake()
    {
        _jumper = GetComponent<Jumper>();
        _rotator = GetComponent<Rotator>();
    }

    private void OnEnable()
    {
        _inputListener.JumpButtonPressed += OnJumpButtonPressed;
        _inputListener.ShootButtonPressed += OnShootButtonPressed;
    }

    private void OnDisable()
    {
        _inputListener.JumpButtonPressed -= OnJumpButtonPressed;
        _inputListener.ShootButtonPressed -= OnShootButtonPressed;
    }

    private void OnJumpButtonPressed()
    {
        _jumper.Jump();
        _rotator.RotateToMax();
        _engineFlameSpritePeeker.Peek();
    }

    private void OnShootButtonPressed()
    {
        _shooter.TryShoot();
    }
}
