using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;


public class SettingUI : MonoBehaviour
{
   [Header("Settings UI")]
   [SerializeField] private Button SettingButton;
   [Header("References")]
   [SerializeField] private GameManager GameManager;
   [SerializeField] private GameObject SettingsPopupObject;
   [SerializeField] private GameObject BlackBackgroundObject;
   [SerializeField] private Button ResumeButton;
   [SerializeField] private Button MainMenuButton;
   [SerializeField] private Button MusicButton;
   [SerializeField] private Button SoundButton;
   [SerializeField] private Button SettingsButton;

   private void OnSettingButtonClicked()
    {
        GameManager.Instance.ChangeGameState(GameState.Paused);
        SettingsPopupObject.SetActive(true);
        BlackBackgroundObject.SetActive(true);
        SettingsPopupObject.transform.DOKill();
        SettingsPopupObject.transform.DOScale(1.5f, 0.5f)
            .SetEase(Ease.OutBack)
            .SetUpdate(true);
    }

    private void OnResumeButtonClicked()
    {
        SettingsPopupObject.transform.DOKill();
        SettingsPopupObject.transform.DOScale(Vector3.zero, 0.3f)
            .SetEase(Ease.InBack)
            .SetUpdate(true)
            .OnComplete(() =>
            {
                SettingsPopupObject.SetActive(false);
                BlackBackgroundObject.SetActive(false);
                GameManager.Instance.ChangeGameState(GameState.Resume);
            });
    }

    private void Awake()
    {
        SettingsPopupObject.transform.localScale = Vector3.zero;
        SettingsPopupObject.SetActive(false);
        BlackBackgroundObject.SetActive(false);

        SettingButton.onClick.AddListener(OnSettingButtonClicked);
        ResumeButton.onClick.AddListener(OnResumeButtonClicked);

    }
}
