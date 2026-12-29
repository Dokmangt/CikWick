using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private WinLoseUI winLoseUI;
    public event Action<GameState> OnGameStateChanged;
    private GameState _CurrentGameState;
    [SerializeField] private int _maxEggsCount = 5;
    private int _currentEggCount;

    private static GameManager _instance;

    public static GameManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindAnyObjectByType<GameManager>();
                if (_instance == null)
                {
                    _instance = new GameObject(nameof(GameManager)).AddComponent<GameManager>();
                }
            }

            return _instance;
        }
    }

    public int CurrentEggCount => _currentEggCount;
    public int MaxEggsCount => _maxEggsCount;
    public bool HasWon { get; private set; }
    public event Action<int, int> OnEggCountChanged;
    public event Action OnGameWon;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        _maxEggsCount = Mathf.Max(1, _maxEggsCount);

        OnEnable();
    }

    private void OnEnable()
    {
        ChangeGameState(GameState.Play);
    }

    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
            Time.timeScale = 1f;
        }
    }

    public void OnEggCollected()
    {
        if (HasWon)
        {
            return;
        }

        _currentEggCount = Mathf.Min(_currentEggCount + 1, _maxEggsCount);
        Debug.Log($"Egg Count: {_currentEggCount}/{_maxEggsCount}");

        if (_currentEggCount >= _maxEggsCount)
        {
            //win
            HasWon = true;
            OnGameWon?.Invoke();
            winLoseUI.OnGameWin();
        }

        OnEggCountChanged?.Invoke(_currentEggCount, _maxEggsCount);
    }
    public void ChangeGameState(GameState _gameState)
    {
        _CurrentGameState = _gameState;
        Time.timeScale = _gameState == GameState.Paused ? 0f : 1f;
        OnGameStateChanged?.Invoke(_gameState);
        Debug.Log($"Game State Changed: {_CurrentGameState}");
    }
}
