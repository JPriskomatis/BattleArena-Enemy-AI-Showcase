using BattleArena.Core;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCamera : MonoBehaviour
{
    [SerializeField] private float zoomSpeed = 2f;
    [SerializeField] private float zoomLerpSpeed = 10f;
    [SerializeField] private float minDistance = 3f;
    [SerializeField] private float maxDistance = 15f;

    private InputSystem_Actions controls;
    private CinemachineOrbitalFollow orbital;
    private Vector2 scrollDelta;
    private float targetZoom;
    private float currentZoom;

    private void Awake()
    {
        orbital = GetComponent<CinemachineOrbitalFollow>();
        controls = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        targetZoom = currentZoom = orbital.Radius;
        controls.Player.Zoom.performed += HandleMouseScroll;
        controls.Enable();
    }

    private void OnDisable()
    {
        controls.Player.Zoom.performed -= HandleMouseScroll;
        controls.Disable();
    }

    private void OnDestroy() => controls?.Dispose();

    private void Update()
    {
        MouseScrollZoom();
        GamePadZoom();

        currentZoom = Mathf.Lerp(currentZoom, targetZoom, Time.deltaTime * zoomLerpSpeed);
        orbital.Radius = currentZoom;
    }

    private void MouseScrollZoom()
    {
        if (scrollDelta.y == 0) return;
        targetZoom = CameraZoom.TargetRadius(orbital.Radius, scrollDelta.y, zoomSpeed, minDistance, maxDistance);
        scrollDelta = Vector2.zero;
    }

    private void GamePadZoom()
    {
        float bumper = controls.Player.GamePadZoom.ReadValue<float>();
        if (bumper == 0) return;
        targetZoom = CameraZoom.TargetRadius(orbital.Radius, bumper, zoomSpeed, minDistance, maxDistance);
    }

    private void HandleMouseScroll(InputAction.CallbackContext context)
    {
        scrollDelta = context.ReadValue<Vector2>();
    }
}