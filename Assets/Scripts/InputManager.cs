using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    private static InputManager _instance;
    public static InputManager Instance
    {
        get
        {
            if (_instance == null) _instance = FindFirstObjectByType<InputManager>();
            return _instance;
        }
        set => _instance = value;
    }


    [SerializeField] private PlayerInput _playerInput;

    private InputAction _escapeAction;
    public static Action OnEscapeEv;
    
    private InputAction _cancelAction;
    public static Action OnCancelEv;

    private InputAction _inventoryAction;
    public static Action OnInventoryEv;
    
    private void Awake()
    {
        Instance = this;
        _cancelAction = _playerInput.actions["Cancel"];
        _cancelAction.performed += OnCancel;
        
        _escapeAction = _playerInput.actions["Escape"];
        _escapeAction.performed += OnEscape;
        
        _inventoryAction = _playerInput.actions["Inventory"];
        _inventoryAction.performed += OnInventory;
    }

    private void OnInventory(InputAction.CallbackContext obj)
    {
        OnInventoryEv?.Invoke();
    }

    private void OnEscape(InputAction.CallbackContext obj)
    {
        OnEscapeEv?.Invoke();
    }

    private void OnCancel(InputAction.CallbackContext obj)
    {
        OnCancelEv?.Invoke();
    }
}
