using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInput))]

public class PlayerStateManager : MonoBehaviour
{
    #region Singleton
    public static PlayerStateManager _instance;

    void Awake()
    {
        _instance = this;
        _inputPlayer = new PlayerInputActionAsset();
    }
    #endregion
    PlayerBaseState _currentState;

    public PlayerMoveState _moveState = new PlayerMoveState();
    public PlayerAttackState _attackState = new PlayerAttackState();
    public PlayerHeavyAttackState _heavyAttackState = new PlayerHeavyAttackState();
    public PlayerAttackDecisionState _attackDecisionState = new PlayerAttackDecisionState();
    public PlayerCastingAbbilityState _castingAbbilityState = new PlayerCastingAbbilityState();

    [SerializeField] internal float _speedMovement;
    [SerializeField] internal float _rotationSpeed;
    [SerializeField] internal AbbilityList[] _abbilityData;
    //[SerializeField] private Transform _abbilitySpawn;
    [SerializeField] internal Animator _animator;
    internal CharacterController _characterController;
    internal Camera _camera;

    #region Input Method
    private PlayerInputActionAsset _inputPlayer;
    internal Vector2 _moveValue;
    internal float _gravity;
    internal bool _attackValue;
    internal bool _openUI;
    internal int _abbilityValue = -1;

    private void OnMove(InputAction.CallbackContext context)
    {
        _moveValue = context.ReadValue<Vector2>();
    }

    private void OnFire(InputAction.CallbackContext context)
    {
        _attackValue = context.action.IsPressed();
    }

    private void OnAbbility(InputAction.CallbackContext context)
    {
        string value = context.action.activeControl.displayName;
        int.TryParse(value, out _abbilityValue);
    }

    private void OnInteraction(InputAction.CallbackContext context)
    {
        _openUI = context.action.IsPressed();
    }

    private void InputReference()
    {
        _inputPlayer.Player.Move.started += context => OnMove(context);
        _inputPlayer.Player.Move.performed += context => OnMove(context);
        _inputPlayer.Player.Move.canceled += context => OnMove(context);

        _inputPlayer.Player.Attack.started += context => OnFire(context);
        _inputPlayer.Player.Attack.canceled += context => OnFire(context);

        _inputPlayer.Player.Abbility.started += context => OnAbbility(context);
        _inputPlayer.Player.Abbility.canceled += _ => _abbilityValue = -1;

        _inputPlayer.Player.OpenUIEquip.started += context => OnInteraction(context);
        _inputPlayer.Player.OpenUIEquip.canceled += context => OnInteraction(context);
    }

    void OnEnable()
    {
        _inputPlayer.Enable();
    }

    void OnDisable()
    {
        _inputPlayer.Disable();
    }
    #endregion

    void Start()
    {
        _characterController = GetComponent<CharacterController>();
        _camera = Camera.main;

        InputReference();

        _currentState = _moveState;
        _currentState.EnterState(this);
    }

    void Update()
    {
        _gravity = -9.81f * Time.deltaTime * 50;

        _currentState.UpdateState(this);

        UIManager._instance._positionPlayer.text = "X = " + transform.position.x.ToString("F1") + ", Y = " + transform.position.y.ToString("F1") + ", Z = " + transform.position.z.ToString("F1");
    }

    internal void SwitchState(PlayerBaseState nextState)
    {
        _currentState = nextState;
        _currentState.EnterState(this);
    }

    internal void ExitState()
    {
        _currentState.ExitState(this);
    }

    internal void SpawnAbbility(int numberAbbility)
    {
        Instantiate(_abbilityData[numberAbbility - 1]._prefabAbbility, transform.position + new Vector3(0, 1.14f, 1.4f), Quaternion.identity);
        _abbilityData[numberAbbility - 1]._isCooldown = true;

        UIManager._instance.GetCooldownData(numberAbbility, _abbilityData[numberAbbility - 1]._prefabAbbility.GetComponent<AbbilityManager>()._abbilityData);
    }
}

[Serializable]
public class AbbilityList
{
    public GameObject _prefabAbbility;
    public bool _isCooldown;
}