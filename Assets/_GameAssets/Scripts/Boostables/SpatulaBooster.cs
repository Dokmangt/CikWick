using UnityEngine;

public class SpatulaBooster : MonoBehaviour , IBoostable
{
    [Header("Refereces")]
    [SerializeField] private Animator _spatulaAnimator;
    [Header("Settings")]
    [SerializeField] private float JumpForce = 10f;
    private bool isActive ;

    private void Awake()
    {
        if (_spatulaAnimator == null)
        {
            _spatulaAnimator = GetComponentInChildren<Animator>();
        }
    }

    public void Boost(PlayerController playerController)
    {
        if(isActive) return;
        Rigidbody playerRigidbody = playerController._playerrigidbody;
        playerRigidbody.linearVelocity = new Vector3(playerRigidbody.linearVelocity.x, 0f, playerRigidbody.linearVelocity.z);
        playerRigidbody.AddForce(Vector3.up * JumpForce, ForceMode.Impulse);
        PlayerBoostAnimation();
        isActive = true;
        Invoke(nameof(ResetActive), 0.2f);
    }
    private void PlayerBoostAnimation()
    {
        if (_spatulaAnimator == null)
        {
            Debug.LogError("SpatulaBooster requires an Animator on itself or a child object.", this);
            return;
        }

        _spatulaAnimator.SetTrigger(Const.IS_SPATULA_JUMPING);
    }
    private void ResetActive()
    {
        isActive = false;
    }
}
