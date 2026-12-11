using UnityEngine;

public class PlayerAnimationControl : MonoBehaviour
{
    [SerializeField] private Animator _playeranimator;
    private StateController _statecontroller;
    private void Awake()
    {
        _statecontroller = GetComponent<StateController>();
    }
    private void SetPlayerAnimations()
    {
        var currentState = _statecontroller.GetCurrentState();
        var isSliding = currentState == PlayerState.Sliding || currentState == PlayerState.Slideidle;
        var isMoving = currentState == PlayerState.Moving || currentState == PlayerState.Sliding;
        var isSlideActive = currentState == PlayerState.Sliding;
        var isJumping = currentState == PlayerState.Jumping;

        _playeranimator.SetBool(Const.IS_MOVING, isMoving);
        _playeranimator.SetBool(Const.IS_SLIDING, isSliding);
        _playeranimator.SetBool(Const.IS_SLIDE_ACTIVE, isSlideActive);
        _playeranimator.SetBool(Const.IS_JUMPING, isJumping);
    }

    private void Update()
    {
        SetPlayerAnimations();
    }
}
