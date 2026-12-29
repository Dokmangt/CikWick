using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WinPopup : MonoBehaviour
{
   [Header("References")]
    [SerializeField] private Button OneMoreButton;
    [SerializeField] private Button MainMenuButton;
    [SerializeField] private TMP_Text TimerText;
    
    private void Awake()
    {
        OneMoreButton.onClick.AddListener(OnOneMoreButtonClicked);
        MainMenuButton.onClick.AddListener(OnMainMenuButtonClicked);

        if (TimerText == null)
        {
            Debug.LogError("WinPopup TimerText is not assigned.", this);
            return;
        }

        TimerUI timerUI = FindAnyObjectByType<TimerUI>();
        if (timerUI == null)
        {
            Debug.LogError("TimerUI was not found in the scene.", this);
            return;
        }

        TimerText.text = timerUI.FormattedElapsedTime;
    }
    private void OnOneMoreButtonClicked()
    {
        SceneManager.LoadScene(SceneNames.Cikwick);
    }
    private void OnMainMenuButtonClicked()
    {
        
    }
}
