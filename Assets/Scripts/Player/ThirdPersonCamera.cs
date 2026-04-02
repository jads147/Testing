using Unity.Cinemachine;
using UnityEngine;

/// <summary>
/// Steuert CinemachineOrbitalFollow im Third-Person-Modus.
/// Wird von PlayerController mit Look-Input versorgt (kein Send/Broadcast nötig).
/// </summary>
[RequireComponent(typeof(CinemachineCamera))]
public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Sensitivity")]
    [SerializeField] private float horizontalSensitivity = 200f;
    [SerializeField] private float verticalSensitivity   = 120f;

    [Header("Vertical Clamp")]
    [SerializeField] private float minVertical = -20f;
    [SerializeField] private float maxVertical =  60f;

    private CinemachineOrbitalFollow _orbital;

    private void Awake()
    {
        _orbital = GetComponent<CinemachineOrbitalFollow>();

        if (_orbital == null)
            Debug.LogError("[ThirdPersonCamera] CinemachineOrbitalFollow fehlt!", this);
    }

    /// <summary>Wird von PlayerController.Update() aufgerufen.</summary>
    public void UpdateLook(Vector2 lookInput)
    {
        if (_orbital == null) return;

        _orbital.HorizontalAxis.Value += lookInput.x * horizontalSensitivity * Time.deltaTime;

        float newVertical = _orbital.VerticalAxis.Value - lookInput.y * verticalSensitivity * Time.deltaTime;
        _orbital.VerticalAxis.Value   = Mathf.Clamp(newVertical, minVertical, maxVertical);
    }
}
