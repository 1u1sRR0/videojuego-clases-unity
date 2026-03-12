using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class FallingPlatform : MonoBehaviour
{
    [Header("Timings")]
    [SerializeField] private float delayBeforeFall = 0.5f;   // ajusta: 0.3 - 0.8 tipo Mario
    [SerializeField] private float waitAtBottom = 0.75f;

    [Header("Fall Limit")]
    [SerializeField] private bool useMinY = true;
    [SerializeField] private float minY = -50f;
    [SerializeField] private float fallDistance = 20f;

    [Header("Foot detection")]
    [SerializeField] private float footTolerance = 0.08f; // tolerancia (0.05 - 0.15)

    private Rigidbody rb;
    private Collider platformCol;
    private Vector3 startPos;
    private bool triggered;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        platformCol = GetComponent<Collider>();

        startPos = transform.position;

        // Estado inicial
        rb.isKinematic = true;
        rb.useGravity = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }

    private float TargetY()
    {
        return useMinY ? minY : (startPos.y - fallDistance);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (triggered) return;

        // Asegura tag en root
        Transform playerRoot = collision.transform.root;
        if (!playerRoot.CompareTag("Player")) return;

        // Collider real del objeto que chocó (normalmente el CapsuleCollider)
        Collider playerCol = collision.collider;
        if (playerCol == null) return;

        // Punto MÁS BAJO del collider del player
        float playerBottomY = playerCol.bounds.min.y;

        // Punto MÁS ALTO de la plataforma
        float platformTopY = platformCol.bounds.max.y;

        // SOLO si el player viene desde arriba (pisando):
        // bottom del player debe estar por encima (o casi encima) del top de la plataforma
        if (playerBottomY >= platformTopY - footTolerance)
        {
            triggered = true;
            StartCoroutine(FallRoutine());
        }
    }

    private IEnumerator FallRoutine()
    {
        yield return new WaitForSeconds(delayBeforeFall);

        rb.isKinematic = false;
        rb.useGravity = true;

        float targetY = TargetY();

        while (rb.position.y > targetY)
            yield return null;

        // parar abajo
        rb.useGravity = false;
        rb.isKinematic = true;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        Vector3 p = rb.position;
        p.y = targetY;
        rb.position = p;

        yield return new WaitForSeconds(waitAtBottom);

        // reset
        rb.position = startPos;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        triggered = false;
    }
}
