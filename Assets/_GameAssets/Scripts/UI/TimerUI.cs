using DG.Tweening;
using UnityEngine;

public class TimerUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform _timerRotatableTransform;
    [SerializeField] private TMPro.TMP_Text _timerText;
    [Header("Settings")]
    [SerializeField] private float _rotationDuration ;
    [SerializeField] private Ease _rotationEase = Ease.Linear;
    private float _elapsedTime;
    private int _lastDisplayedSecond = -1;

    void Start()
    {
        PlayRotationAnimation();
        UpdateTimerUI();
    }

    void Update()
    {
        if (GameManager.Instance.HasWon)
        {
            return;
        }

        _elapsedTime += Time.deltaTime;
        UpdateTimerUI();
    }

    private void PlayRotationAnimation()
    {
        _timerRotatableTransform.DORotate(new Vector3(0f,0f,-360f), _rotationDuration,RotateMode.FastBeyond360).SetEase(_rotationEase).SetLoops(-1, LoopType.Restart);
            
    }

    private void UpdateTimerUI()
    {
        int totalSeconds = Mathf.FloorToInt(_elapsedTime);
        if (totalSeconds == _lastDisplayedSecond)
        {
            return;
        }

        _lastDisplayedSecond = totalSeconds;
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;
        _timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}
