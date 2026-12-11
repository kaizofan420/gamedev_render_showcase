using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Camera))]
public class FreeFlyCamera : MonoBehaviour
{
    [Header("Cursor Settings")]
    [SerializeField] private bool _active = true;
    [SerializeField] private bool _enableRotation = true;
    [SerializeField] private float _mouseSense = 0.15f;

    [Header("Movement Settings")]
    [SerializeField] private bool _enableTranslation = true;
    [SerializeField] private float _translationSpeed = 55f;

    [SerializeField] private bool _enableMovement = true;
    [SerializeField] private float _movementSpeed = 10f;
    [SerializeField] private float _boostedSpeed = 50f;
    [SerializeField] private Key _boostSpeed = Key.LeftShift;
    [SerializeField] private Key _moveUp = Key.E;
    [SerializeField] private Key _moveDown = Key.Q;

    [Header("Acceleration & Reset")]
    [SerializeField] private bool _enableSpeedAcceleration = true;
    [SerializeField] private float _speedAccelerationFactor = 1.5f;
    [SerializeField] private Key _initPositonButton = Key.R;

    private CursorLockMode _wantedMode;
    private float _currentIncrease = 1f;
    private float _currentIncreaseMem = 0f;

    private Vector3 _initPosition;
    private Vector3 _initRotation;

    private void Start()
    {
        _initPosition = transform.position;
        _initRotation = transform.eulerAngles;
    }

    private void OnEnable()
    {
        if (_active)
            _wantedMode = CursorLockMode.Locked;
    }

    private void SetCursorState()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = _wantedMode = CursorLockMode.None;
        }

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            _wantedMode = CursorLockMode.Locked;
        }

        Cursor.lockState = _wantedMode;
        Cursor.visible = (CursorLockMode.Locked != _wantedMode);
    }

    private void CalculateCurrentIncrease(bool moving)
    {
        _currentIncrease = Time.deltaTime;

        if (!_enableSpeedAcceleration || _enableSpeedAcceleration && !moving)
        {
            _currentIncreaseMem = 0f;
            return;
        }

        _currentIncreaseMem += Time.deltaTime * (_speedAccelerationFactor - 1f);
        _currentIncrease = Time.deltaTime + Mathf.Pow(_currentIncreaseMem, 3f) * Time.deltaTime;
    }

    private void Update()
    {
        if (!_active)
            return;

        SetCursorState();

        if (Cursor.visible)
            return;

        Keyboard keyboard = Keyboard.current;
        Mouse mouse = Mouse.current;

        if (_enableTranslation && mouse != null)
        {
            float scrollY = mouse.scroll.ReadValue().y;
            if (scrollY != 0f)
            {
                float normalizedScroll = Mathf.Sign(scrollY);
                transform.Translate(Vector3.forward * (normalizedScroll * Time.deltaTime * _translationSpeed));
            }
        }

        if (_enableMovement && keyboard != null)
        {
            Vector3 deltaPosition = Vector3.zero;
            float currentSpeed = _movementSpeed;

            if (keyboard[_boostSpeed].isPressed)
                currentSpeed = _boostedSpeed;

            if (keyboard.wKey.isPressed)
                deltaPosition += transform.forward;

            if (keyboard.sKey.isPressed)
                deltaPosition -= transform.forward;

            if (keyboard.aKey.isPressed)
                deltaPosition -= transform.right;

            if (keyboard.dKey.isPressed)
                deltaPosition += transform.right;

            if (keyboard[_moveUp].isPressed)
                deltaPosition += transform.up;

            if (keyboard[_moveDown].isPressed)
                deltaPosition -= transform.up;

            CalculateCurrentIncrease(deltaPosition != Vector3.zero);
            transform.position += deltaPosition * (currentSpeed * _currentIncrease);
        }

        if (_enableRotation && mouse != null)
        {
            Vector2 mouseDelta = mouse.delta.ReadValue();

            transform.rotation *= Quaternion.AngleAxis(-mouseDelta.y * _mouseSense, Vector3.right);

            transform.rotation = Quaternion.Euler(
                transform.eulerAngles.x,
                transform.eulerAngles.y + mouseDelta.x * _mouseSense,
                transform.eulerAngles.z
            );
        }

        if (keyboard != null && keyboard[_initPositonButton].wasPressedThisFrame)
        {
            transform.position = _initPosition;
            transform.eulerAngles = _initRotation;
        }
    }
}
