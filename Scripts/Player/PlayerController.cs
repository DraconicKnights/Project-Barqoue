using Player;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Player speed and Jump Values")] 
    [SerializeField] private float _playerSpeed;
    
    [Header("Wing Boost Ability")] 
    [SerializeField] private float _wingBoostMultiplier = 2f;
    [SerializeField] private float _wingBoostCooldown = 5f;

    private PlayerHandler _playerHandler;
    private PlayerEntity _playerEntity;
    private Rigidbody2D _rigidbody2D;
    private Vector2 _moveInput;
    private bool _boostAbilityUsed;
    private float _boostAbilityTimer;
    private float _currentSpeed;
    
    private void Awake()
    {
        _playerHandler = GetComponent<PlayerHandler>();
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _playerEntity = GetComponent<PlayerEntity>();
    }

    private void Start()
    {
        _rigidbody2D.freezeRotation = true;
        _currentSpeed = _playerSpeed;
    }

    private void OnEnable()
    {
        _playerHandler.OnMove += PlayerMovementActionCall;
        _playerHandler.OnMoveStopped += PlayerMovementStoppedActionCall;
        _playerHandler.OnBoost += PlayerMovementBoostActionCall;
        _playerHandler.OnSwipeLeft += PlayerSwipeLeftActionCall;
        _playerHandler.OnSwipeRight += PlayerSwipeRightActionCall;
        _playerHandler.OnInventoryTrigger += PlayerHandlerOnOnInventoryActionCall;    
    }

    private void OnDisable()
    {
        _playerHandler.OnMove -= PlayerMovementActionCall;
        _playerHandler.OnMoveStopped -= PlayerMovementStoppedActionCall;
        _playerHandler.OnBoost -= PlayerMovementBoostActionCall;
        _playerHandler.OnSwipeLeft -= PlayerSwipeLeftActionCall;
        _playerHandler.OnSwipeRight -= PlayerSwipeRightActionCall;
        _playerHandler.OnInventoryTrigger -= PlayerHandlerOnOnInventoryActionCall;        
    }

    private void Update()
    {
        WingAbilityCheck();
    }
    
    private void FixedUpdate()
    {
        Vector2 movement = _moveInput * _currentSpeed;
        _rigidbody2D.velocity = movement;
    }
    
    /// <summary>
    /// Player Wing Flap Ability Call
    /// </summary>
    private void WingAbilityCheck()
    {
        if (!_boostAbilityUsed) return;
        _boostAbilityTimer -= Time.deltaTime;
        if (_boostAbilityTimer <= 0)
        {
            _boostAbilityUsed = false;
            _currentSpeed = _playerSpeed; 
        }
    }

    /// <summary>
    /// Player Movement bost call 
    /// </summary>
    private void PlayerMovementBoostActionCall()
    {
        if (!_boostAbilityUsed)
        {
            _boostAbilityUsed = true;
            _boostAbilityTimer = _wingBoostCooldown;
            _currentSpeed = _playerSpeed * _wingBoostMultiplier; 
        }
    }
    
    private void PlayerMovementStoppedActionCall()
    {
        _moveInput = Vector2.zero;
    }

    private void PlayerMovementActionCall(Vector2 obj)
    {
        _moveInput = obj;
    }
    
    private void PlayerSwipeLeftActionCall()
    {
        _playerEntity.UseItem();
    }
    
    private void PlayerSwipeRightActionCall()
    {
        
    }
    
    private void PlayerHandlerOnOnInventoryActionCall()
    {
        
    }
    
}