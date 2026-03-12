using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MovingPlatformClase : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float velocidad = 2f;

    [Tooltip("Arrastra aquí el objeto vacío (MoveTarget_A) de la escena")]
    [SerializeField] private Transform destino;

    private Vector3 posicionInicial;
    private Vector3 posicionFinal;

    private Rigidbody rb;
    private bool voyALaFinal = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        posicionInicial = transform.position;

        if (destino == null)
        {
            Debug.LogError($"[{name}] No hay DESTINO asignado en el Inspector. Arrastra MoveTarget_A al campo Destino.");
            enabled = false;
            return;
        }

        posicionFinal = destino.position;
    }

    private void FixedUpdate()
    {
        Vector3 posActual = rb.position;

        Vector3 objetivo = voyALaFinal ? posicionFinal : posicionInicial;

        Vector3 newPosition = Vector3.MoveTowards(
            posActual,
            objetivo,
            velocidad * Time.fixedDeltaTime
        );

        rb.MovePosition(newPosition);

        if (Vector3.Distance(newPosition, posicionFinal) < 0.01f)
            voyALaFinal = false;
        else if (Vector3.Distance(newPosition, posicionInicial) < 0.01f)
            voyALaFinal = true;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(Application.isPlaying ? posicionInicial : transform.position, 0.1f);

        if (destino != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawSphere(destino.position, 0.1f);
            Gizmos.DrawLine(Application.isPlaying ? posicionInicial : transform.position, destino.position);
        }
    }
#endif
}
