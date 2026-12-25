using TMPro;
using UnityEngine;

public class EggCounterUI : MonoBehaviour
{
    [SerializeField] private TMP_Text _eggCounterText;
    private GameManager _gameManager;

    private void Awake()
    {
        if (_eggCounterText == null)
        {
            _eggCounterText = GetComponentInChildren<TMP_Text>(true);
        }
    }

    private void OnEnable()
    {
        _gameManager = GameManager.Instance;
        _gameManager.OnEggCountChanged += UpdateEggCounter;
        UpdateEggCounter(_gameManager.CurrentEggCount, _gameManager.MaxEggsCount);
    }

    private void OnDisable()
    {
        if (_gameManager != null)
        {
            _gameManager.OnEggCountChanged -= UpdateEggCounter;
            _gameManager = null;
        }
    }

    private void UpdateEggCounter(int currentEggCount, int maxEggCount)
    {
        if (_eggCounterText != null)
        {
            _eggCounterText.text = $"{currentEggCount}/{maxEggCount}";
        }
    }
}
