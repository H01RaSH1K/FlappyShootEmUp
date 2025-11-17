using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class GameStarter : MonoBehaviour
{
    [SerializeField] private Destructible _terminatorDestructible;
    [SerializeField] private Screen _startScreen;
    [SerializeField] private Screen _endScreen;
    [SerializeField] private List<Restartable> _restartableSystems;

    [SerializeField] private float _pausedTimeScale = 0f;
    [SerializeField] private float _unpausedTimeScale = 1;

    private void Start()
    {
        Time.timeScale = _pausedTimeScale;
        _startScreen.Open();
    }

    private void OnEnable()
    {
        _startScreen.StartButtonClicked += OnStartButtonClicked;
        _endScreen.StartButtonClicked += OnStartButtonClicked;
        _terminatorDestructible.Destructed += OnTerminatorDestructed;
    }

#if UNITY_EDITOR
    [ContextMenu("Find All Restartable Systems In Scene")]
    private void FindAllRestartables()
    {
        _restartableSystems.Clear();
        _restartableSystems.AddRange(FindObjectsOfType<Restartable>(true));
        EditorUtility.SetDirty(this);
    }
#endif

    private void OnTerminatorDestructed(Destructible _)
    {
        Time.timeScale = _pausedTimeScale;
        _endScreen.Open();
    }

    private void OnStartButtonClicked()
    {
        _startScreen.Close();
        _endScreen.Close();
        StartGame();
    }

    private void StartGame()
    {
        foreach (Restartable restartable in _restartableSystems)
            restartable.Restart();

        Time.timeScale = _unpausedTimeScale;
    }
}
