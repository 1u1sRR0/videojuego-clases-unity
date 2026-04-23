using UnityEngine;

public class GunController : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Camera playerCamera;

    [Header("Disparo")]
    [SerializeField] private float range = 100f;
    [SerializeField] private float fireRate = 0.2f;
    [SerializeField] private int damage = 25;

    private float nextTimeToFire = 0f;

    private void Update()
    {
        if (Input.GetMouseButton(0) && Time.time >= nextTimeToFire)
        {
            nextTimeToFire = Time.time + fireRate;
            Shoot();
        }
    }

    private void Shoot()
    {
        if (playerCamera == null)
        {
            Debug.LogWarning("No hay cámara asignada en GunController");
            return;
        }

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, range))
        {
            Debug.Log("Le diste a: " + hit.collider.name);

            Health health = hit.collider.GetComponent<Health>();

            if (health == null)
                health = hit.collider.GetComponentInParent<Health>();

            if (health == null)
                health = hit.collider.GetComponentInChildren<Health>();

            if (health != null)
            {
                health.TakeDamage(damage);
            }
        }
    }
}