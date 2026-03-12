using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class FallingPlatform : MonoBehaviour
{
    [Header("Timings")]
    [SerializeField] private float delayBeforeFall = 0.5f;
    [SerializeField] private float waitAtBottom = 0.75f;

    [Header("Fall Limit")]
    [SerializeField] private bool useMinY = true;
    [SerializeField] private float minY = -50f;
    [SerializeField] private float fallDistance = 20f;

    [Header("Foot detection")]
    [SerializeField] private float footTolerance = 0.08f;

    private Rigidbody rb;
    private Collider platformCol;
    private Vector3 startPos;
    private Quaternion startRot;
    private bool triggered;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        platformCol = GetComponent<Collider>();

        startPos = transform.position;
        startRot = transform.rotation;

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

        Transform playerRoot = collision.transform.root;
        if (!playerRoot.CompareTag("Player")) return;

        Collider playerCol = collision.collider;
        if (playerCol == null) return;

        float playerBottomY = playerCol.bounds.min.y;
        float platformTopY = platformCol.bounds.max.y;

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

        rb.useGravity = false;
        rb.isKinematic = true;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        Vector3 p = rb.position;
        p.y = targetY;
        rb.position = p;

        yield return new WaitForSeconds(waitAtBottom);

        ResetPlatform();
    }

    private void ResetPlatform()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.useGravity = false;
        rb.isKinematic = true;

        transform.position = startPos;
        transform.rotation = startRot;

        triggered = false;
    }
}