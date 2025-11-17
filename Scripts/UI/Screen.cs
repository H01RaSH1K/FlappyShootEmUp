using System;
using UnityEngine;
using UnityEngine.UI;

public class Screen : MonoBehaviour
{
    [SerializeField] private CanvasGroup _screenGroup;
    [SerializeField] private Button _startButton;

    public event Action StartButtonClicked;

    private void OnEnable()
    {
        _startButton.onClick.AddListener(OnButtonClicked);
    }

    private void OnDisable()
    {
        _startButton.onClick.RemoveListener(OnButtonClicked);
    }

    public void Close()
    {
        _screenGroup.alpha = 0f;
        _startButton.interactable = false;
    }

    public void Open()
    {
        _screenGroup.alpha = 1f;
        _startButton.interactable = true;
    }

    protected void OnButtonClicked()
    {
        StartButtonClicked?.Invoke();
    }
}
