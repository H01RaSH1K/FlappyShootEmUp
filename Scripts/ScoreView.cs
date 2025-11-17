using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class ScoreView : MonoBehaviour
{
    [SerializeField] private ScoreCounter _scoreCounter;
    private TextMeshProUGUI _text;

    private void Awake()
    {
        _text = GetComponent<TextMeshProUGUI>();
    }

    private void OnEnable()
    {
        _scoreCounter.CountChanged += OnCountChanged;
    }

    private void OnDisable()
    {
        _scoreCounter.CountChanged -= OnCountChanged;
    }

    private void OnCountChanged(int count)
    {
        _text.text = count.ToString();
    }
}
