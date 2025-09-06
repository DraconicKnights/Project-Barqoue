using System;
using UnityEngine;

/// <summary>
/// Player Handler Controller
/// Used for dealing with all Input actions related calls and for ease of management
/// </summary>
public class PlayerHandler : MonoBehaviour
{
    private PlayerInputActions _playerInputActions;
    public event Action<Vector2> OnMove;
    public event Action OnMoveStopped;
    public event Action OnBoost;
    public event Action OnSwipeLeft;
    public event Action OnSwipeRight;
    public event Action OnInventoryTrigger;

    private void Awake()
    {
        _playerInputActions = new PlayerInputActions();
    }

    private void OnEnable()
    {
        _playerInputActions.Enable();
        _playerInputActions.Player.Movement.performed += ctx => OnMove?.Invoke(ctx.ReadValue<Vector2>());
        _playerInputActions.Player.Movement.canceled += ctx => OnMoveStopped?.Invoke();
        _playerInputActions.Player.Boost.performed += _ => OnBoost?.Invoke();
        _playerInputActions.Player.SwipeActionLeft.performed += _ => OnSwipeLeft?.Invoke();
        _playerInputActions.Player.SwipeActionRight.performed += _ => OnSwipeRight?.Invoke();
        _playerInputActions.Player.Inventory.performed += _ => OnInventoryTrigger?.Invoke();

    }

    private void OnDisable()
    {
        if (_playerInputActions == null) return;
        _playerInputActions.Player.Movement.performed -= ctx => OnMove?.Invoke(ctx.ReadValue<Vector2>());
        _playerInputActions.Player.Movement.canceled -= ctx => OnMoveStopped?.Invoke();
        _playerInputActions.Player.Boost.performed -= _ => OnBoost?.Invoke();
        _playerInputActions.Player.SwipeActionLeft.performed -= _ => OnSwipeLeft?.Invoke();
        _playerInputActions.Player.SwipeActionRight.performed -= _ => OnSwipeRight?.Invoke();
        _playerInputActions.Player.Inventory.performed -= _ => OnInventoryTrigger?.Invoke();
        _playerInputActions.Disable();
    }
}
