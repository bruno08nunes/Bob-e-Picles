using UnityEngine;
using UnityEngine.InputSystem;

public class GameStatusManager : MonoBehaviour
{
    public static GameStatusManager Instance { get; private set; }

    public bool isSingleplayer;

    public PlayerInput playerInput2;

    private void OnEnable()
    {
        InputSystem.onDeviceChange += OnDeviceChange;
    }

    private void OnDisable()
    {
        InputSystem.onDeviceChange -= OnDeviceChange;
    }

    private void OnDeviceChange(InputDevice device, InputDeviceChange change)
    {
        if (!isSingleplayer || playerInput2 == null)
            return;

        if (device is not Gamepad gamepad)
            return;

        if (change == InputDeviceChange.Added ||
            change == InputDeviceChange.Reconnected)
        {
            ConnectGamepad(gamepad);
        }
    }

    private void ConnectGamepad(Gamepad gamepad)
    {
        if (playerInput2.currentControlScheme == "Gamepad")
            return;

        playerInput2.SwitchCurrentControlScheme(
            "Gamepad",
            gamepad
        );

        Debug.Log($"Picles agora utiliza: {gamepad.displayName}");
    }

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
