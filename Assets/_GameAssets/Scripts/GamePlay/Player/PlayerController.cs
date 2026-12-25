using UnityEngine;
using System;

public class PlayerController : MonoBehaviour
{
    public event Action <PlayerState> OnPlayerStateChanged;
    public event Action<float> OnMovementBoostChanged;
    public event Action<bool> OnJumpBoostChanged;
    [Header("Movement")]
    [SerializeField] private KeyCode movementkey;
    [SerializeField] private float movementSpeed;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float playerHeight;
    [SerializeField] private float groundDrag;
    [Header("JumpSettings")]
    [SerializeField] private KeyCode JumpKey;
    [SerializeField] private float JumpForce;
    [SerializeField] private bool canjump;
    [SerializeField] private float jumpCooldown;
    [Header("Slide Settings")]
    [SerializeField] private KeyCode slideKey;
    [SerializeField] private bool sliding;
    [SerializeField] private float slidemultiplier;
    [SerializeField] private float slideDrag;
    private StateController _statecontroller;
    
    private void SetJump()
    {
        _playerrigidbody.linearVelocity = new Vector3(_playerrigidbody.linearVelocity.x, 0f, _playerrigidbody.linearVelocity.z);
        _playerrigidbody.AddForce(Vector3.up * JumpForce, ForceMode.Impulse);
    }
    private Vector3 _movementDirection;
    private float _HorizontalInput, _VerticalInput;
    private float _startingmovementSpeed ,_startingjumpforce;
    [SerializeField] private Transform _playerorientation;
    public Rigidbody _playerrigidbody;
    private void Awake()
    {
        _playerrigidbody = GetComponent<Rigidbody>();
        _playerrigidbody.freezeRotation = true;
        _statecontroller = GetComponent<StateController>();
        _startingmovementSpeed = movementSpeed;
        _startingjumpforce = JumpForce;
    }
    private void Setinput()
    {
        _HorizontalInput = Input.GetAxis("Horizontal");
        _VerticalInput = Input.GetAxis("Vertical");
        if (Input.GetKeyDown(JumpKey) && canjump && IsGrounded())
        {
            canjump = false;
            SetJump();
            Invoke(nameof(ResetJump), jumpCooldown);
        }
        if (Input.GetKeyDown(slideKey))
        {
            sliding = true;

        }
        else if (Input.GetKeyUp(slideKey))
        {
            sliding = false;
        }
    }
    private void Update()
    {
        if (GameManager.Instance.HasWon)
        {
            return;
        }

        Setinput();
        SetPlayerDrag();
        LimitPlayerSpeed();
        SetStates();
    }
    private void FixedUpdate()
    {
        if (GameManager.Instance.HasWon)
        {
            _playerrigidbody.linearVelocity = Vector3.zero;
            return;
        }

        Movement();
    }
    private void Movement()
    {
        _movementDirection = _playerorientation.forward * _VerticalInput + _playerorientation.right * _HorizontalInput;
        float speedMultiplier = sliding ? slidemultiplier : 1f;
        _playerrigidbody.AddForce(
            _movementDirection.normalized * movementSpeed * speedMultiplier,
            ForceMode.Force);
    }
    private void ResetJump()
    {
        canjump = true;
    }
    #region Helpers Functions
    private bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, playerHeight * 0.5f + 0.2f, groundLayer);
    }
    private void SetPlayerDrag()
    {
        if (sliding)
        {
            _playerrigidbody.linearDamping = slideDrag;
        }
        else
        {
            _playerrigidbody.linearDamping = groundDrag;
        }
    }
    private void LimitPlayerSpeed()
    {
        Vector3 flatVelocity = new Vector3(_playerrigidbody.linearVelocity.x, 0f, _playerrigidbody.linearVelocity.z);
        float maxSpeed = sliding ? movementSpeed * slidemultiplier : movementSpeed;
        if (flatVelocity.magnitude > maxSpeed)
        {
            Vector3 limitedVelocity = flatVelocity.normalized * maxSpeed;
            _playerrigidbody.linearVelocity = new Vector3(limitedVelocity.x, _playerrigidbody.linearVelocity.y, limitedVelocity.z);
        }
    }
    public void SetStates()
    {
        var movementDirection = _playerorientation.forward * _VerticalInput + _playerorientation.right * _HorizontalInput;
        var isgrounded = IsGrounded();
        var currentstate = _statecontroller.GetCurrentState();
        var isMoving = movementDirection.sqrMagnitude > 0.0001f;
        PlayerState newstate;
        if (!isgrounded)
        {
            newstate = PlayerState.Jumping;
        }
        else if (sliding)
        {
            newstate = isMoving ? PlayerState.Sliding : PlayerState.Slideidle;
        }
        else
        {
            newstate = isMoving ? PlayerState.Moving : PlayerState.Idle;
        }

        if( newstate != currentstate)
        {
            _statecontroller.ChangeState(newstate);
            OnPlayerStateChanged?.Invoke(newstate);
        }

    }
    public void SetMovementSpeed(float speed , float duration)
    {
        movementSpeed += speed;
        CancelInvoke(nameof(ResetMovementSpeed));
        OnMovementBoostChanged?.Invoke(movementSpeed - _startingmovementSpeed);
        Invoke(nameof(ResetMovementSpeed), duration);
    }
    private void ResetMovementSpeed()
    {
        movementSpeed = _startingmovementSpeed;
        OnMovementBoostChanged?.Invoke(0f);
    }
    public void SetJumpForce(float force , float duration)
    {
        JumpForce += force;
        CancelInvoke(nameof(ResetJumpForce));
        OnJumpBoostChanged?.Invoke(true);
        Invoke(nameof(ResetJumpForce), duration);
    }
    private void ResetJumpForce()
    {
        JumpForce = _startingjumpforce;
        OnJumpBoostChanged?.Invoke(false);
    }
    #endregion
}