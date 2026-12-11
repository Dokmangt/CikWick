using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUI : MonoBehaviour
{
    [Header("Player Health UI")]
    [SerializeField] private Image[] _playerHealthImages;

   [Header("Player Health Sprites")]
   [SerializeField] private Sprite _playerHealtySprite;
   [SerializeField] private Sprite _playerUnHealtySprite;
   [Header("Settings")]
   [SerializeField] private float _scaleDuration;

   private RectTransform[] _playerHealthTransform;

    private void Awake()
    {
         _playerHealthTransform = new RectTransform[_playerHealthImages.Length];
        for (int i = 0; i < _playerHealthImages.Length; i++)
        {
            _playerHealthTransform[i] = _playerHealthImages[i].GetComponent<RectTransform>();
        }
    }
    public void AnimatedDamage(int currentHealth)
    {
        for (int i = 0; i < _playerHealthImages.Length; i++)
        {
            if (i < currentHealth)
            {
                _playerHealthImages[i].sprite = _playerHealtySprite;
            }
            else
            {
                AnimateDamageSprite(_playerHealthImages[i],_playerHealthTransform[i]);
            }
        }
    }

    public void AnimatedDamageForAll(int currentHealth)
    {
        for (int i = 0; i < _playerHealthImages.Length; i++)
        {
            if (i < currentHealth)
            {
                _playerHealthImages[i].sprite = _playerHealtySprite;
            }
            else
            {
                AnimateDamageSprite(_playerHealthImages[i],_playerHealthTransform[i]);
            }
        }
    }
    private void AnimateDamageSprite(Image activeImage,RectTransform activeImageTransform)
    {
      activeImageTransform.DOScale(0f,_scaleDuration).SetEase(Ease.InBack).OnComplete(() =>
      {
          activeImage.sprite = _playerUnHealtySprite;
          activeImageTransform.DOScale(1f,_scaleDuration).SetEase(Ease.OutBack);
      });
    }
}
 