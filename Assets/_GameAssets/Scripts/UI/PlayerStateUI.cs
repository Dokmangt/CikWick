using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class PlayerStateUI : MonoBehaviour
{
   [Header("References")]
   [SerializeField] private PlayerController _playerController;
   [SerializeField] private RectTransform _playerWalkingTransform;
   [SerializeField] private RectTransform _playerslidingTransform;
   [SerializeField] private Image _speedBoosterImage;
   [SerializeField] private Image _slowingBoosterImage;
   [SerializeField] private Image _jumpBoosterImage;

   [Header("Sprites")]
   [SerializeField] private Sprite _playerWalkingActiveSprite;
   [SerializeField] private Sprite _playerWalkingPassiveSprite;
   [SerializeField] private Sprite _playerSlidingPassiveSprite;
   [SerializeField] private Sprite _playerSlidingActiveSprite;
   [SerializeField] private Sprite _speedBoosterActiveSprite;
   [SerializeField] private Sprite _speedBoosterInactiveSprite;
   [SerializeField] private Sprite _slowingBoosterActiveSprite;
   [SerializeField] private Sprite _slowingBoosterInactiveSprite;
   [SerializeField] private Sprite _jumpBoosterActiveSprite;
   [SerializeField] private Sprite _jumpBoosterInactiveSprite;

   private Image _playerWalkingImage;
   private Image _playerSlidingImage;

   void Awake()
   {
      _playerWalkingImage = _playerWalkingTransform.GetComponent<Image>();
      _playerSlidingImage = _playerslidingTransform.GetComponent<Image>();

      _speedBoosterImage = ResolveImage(_speedBoosterImage, "PlayerBoostersSpeed");
      _slowingBoosterImage = ResolveImage(_slowingBoosterImage, "PlayerBoostersSlowing");
      _jumpBoosterImage = ResolveImage(_jumpBoosterImage, "PlayerBoostersJump");

      _speedBoosterActiveSprite = ResolveSprite(_speedBoosterActiveSprite, "Assets/_GameAssets/Sprites/Images/SpeedBoosterActiveSprite.png");
      _speedBoosterInactiveSprite = ResolveSprite(_speedBoosterInactiveSprite, "Assets/_GameAssets/Sprites/Images/SpeedBoosterInactiveSprite.png");
      _slowingBoosterActiveSprite = ResolveSprite(_slowingBoosterActiveSprite, "Assets/_GameAssets/Sprites/Images/SlowingBoosterActive.png");
      _slowingBoosterInactiveSprite = ResolveSprite(_slowingBoosterInactiveSprite, "Assets/_GameAssets/Sprites/Images/SlowingBoosterInactive.png");
      _jumpBoosterActiveSprite = ResolveSprite(_jumpBoosterActiveSprite, "Assets/_GameAssets/Sprites/Images/JumpingBoostActiveSprite.png");
      _jumpBoosterInactiveSprite = ResolveSprite(_jumpBoosterInactiveSprite, "Assets/_GameAssets/Sprites/Images/JumpingBoostInactiveSprite.png");
   }

   void Start()
   {
      _playerController.OnPlayerStateChanged += PlayerController_OnPlayerStateChanged;
      _playerController.OnMovementBoostChanged += PlayerController_OnMovementBoostChanged;
      _playerController.OnJumpBoostChanged += PlayerController_OnJumpBoostChanged;

      SetStateUserInterface(_playerWalkingActiveSprite, _playerSlidingPassiveSprite, _playerWalkingTransform, _playerslidingTransform);
      SetMovementBoostUserInterface(0f);
      SetJumpBoostUserInterface(false);
   }

   private void OnDestroy()
   {
      if (_playerController == null)
      {
         return;
      }

      _playerController.OnPlayerStateChanged -= PlayerController_OnPlayerStateChanged;
      _playerController.OnMovementBoostChanged -= PlayerController_OnMovementBoostChanged;
      _playerController.OnJumpBoostChanged -= PlayerController_OnJumpBoostChanged;
      _playerWalkingTransform.DOKill();
      _playerslidingTransform.DOKill();
   }

   private void PlayerController_OnPlayerStateChanged(PlayerState playerState)
   {
      switch (playerState)
      {
         case PlayerState.Idle:
         case PlayerState.Moving:
         SetStateUserInterface(_playerWalkingActiveSprite, _playerSlidingPassiveSprite, _playerWalkingTransform, _playerslidingTransform);
         break;
         case PlayerState.Sliding:
         case PlayerState.Slideidle:
         SetStateUserInterface(_playerWalkingPassiveSprite, _playerSlidingActiveSprite, _playerWalkingTransform, _playerslidingTransform);
         break;
      }
   }

   private void PlayerController_OnMovementBoostChanged(float speedChange)
   {
      SetMovementBoostUserInterface(speedChange);
   }

   private void PlayerController_OnJumpBoostChanged(bool isActive)
   {
      SetJumpBoostUserInterface(isActive);
   }

   private void SetStateUserInterface(Sprite playerWalkingSprite, Sprite playerSlidingSprite,RectTransform ActiveTransform, RectTransform PassiveTransform)
   {
      _playerWalkingImage.sprite = playerWalkingSprite;
      _playerSlidingImage.sprite = playerSlidingSprite;

      MoveToX(ActiveTransform, -3f);
      MoveToX(PassiveTransform, -2f);
   }

   private void MoveToX(RectTransform target, float x)
   {
      target.DOKill();
      if (!Mathf.Approximately(target.anchoredPosition.x, x))
      {
         target.DOAnchorPosX(x, 0.5f);
      }
   }

   private void SetMovementBoostUserInterface(float speedChange)
   {
      if (_speedBoosterImage != null)
      {
         Sprite sprite = speedChange > 0f ? _speedBoosterActiveSprite : _speedBoosterInactiveSprite;
         if (sprite != null)
         {
            _speedBoosterImage.sprite = sprite;
         }
      }

      if (_slowingBoosterImage != null)
      {
         Sprite sprite = speedChange < 0f ? _slowingBoosterActiveSprite : _slowingBoosterInactiveSprite;
         if (sprite != null)
         {
            _slowingBoosterImage.sprite = sprite;
         }
      }
   }

   private void SetJumpBoostUserInterface(bool isActive)
   {
      Sprite sprite = isActive ? _jumpBoosterActiveSprite : _jumpBoosterInactiveSprite;
      if (_jumpBoosterImage != null && sprite != null)
      {
         _jumpBoosterImage.sprite = sprite;
      }
   }

   private Image ResolveImage(Image image, string objectName)
   {
      if (image != null)
      {
         return image;
      }

      GameObject target = GameObject.Find(objectName);
      if (target != null && target.TryGetComponent(out Image resolvedImage))
      {
         return resolvedImage;
      }

      Debug.LogError($"PlayerStateUI is missing the Image reference for '{objectName}'. Assign it in the Inspector.", this);
      return null;
   }

   private Sprite ResolveSprite(Sprite sprite, string assetPath)
   {
      if (sprite != null)
      {
         return sprite;
      }

#if UNITY_EDITOR
      sprite = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
      if (sprite != null)
      {
         return sprite;
      }
#endif

      Debug.LogError($"PlayerStateUI could not load sprite at '{assetPath}'. Assign it in the Inspector.", this);
      return null;
   }
}
