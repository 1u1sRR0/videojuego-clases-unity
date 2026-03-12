using UnityEngine;

public class ThirdPersonCameraLook : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;     // PLAYER
    [SerializeField] private Transform cam;        // Main Camera (arrástrala aquí)

    [Header("Look")]
    [SerializeField] private float sensitivity = 200f;
    [SerializeField] private float minPitch = -30f;
    [SerializeField] private float maxPitch = 60f;

    [Header("Offsets (local to pivot)")]
    [SerializeField] private float pivotHeight = 1.2f;     // altura del pivot sobre el player
    [SerializeField] private float distance = 4.0f;        // atrás
    [SerializeField] private float sideOffset = 0.6f;      // derecha
    [SerializeField] private float cameraHeight = 0.2f;    // un pelín arriba en el pivot

    private float yaw;
    private float pitch;

    private void Start()
    {
        if (player == null)
        {
            Debug.LogError("ThirdPersonCameraLook: Falta asignar 'player'.");
            enabled = false;
            return;
        }

        if (cam == null)
        {
            Debug.LogError("ThirdPersonCameraLook: Falta asignar 'cam' (Main Camera).");
            enabled = false;
            return;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void LateUpdate()
    {
        // 1) El pivot sigue al player (sin depender del collider)
        transform.position = player.position + Vector3.up * pivotHeight;

        // 2) Rotación por mouse
        float mx = Input.GetAxis("Mouse X") * sensitivity * Time.deltaTime;
        float my = Input.GetAxis("Mouse Y") * sensitivity * Time.deltaTime;

        yaw += mx;
        pitch -= my;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);

        // 3) Colocación de la cámara (local respecto al pivot)
        cam.localPosition = new Vector3(sideOffset, cameraHeight, -distance);
        cam.localRotation = Quaternion.identity;
    }
}
