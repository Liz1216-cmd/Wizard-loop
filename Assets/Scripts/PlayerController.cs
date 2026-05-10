using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Shooting Settings")]
    public GameObject fireballPrefab;   
    public Transform firePoint;         
    public float fireForce = 15f;
    public float fireRate = 1f;       
    private float nextFireTime = 0f;

    [Header("Rotation Settings")]
    public Camera mainCamera;           
    public float rotationSpeed = 10f;  

    void Update()
    {
        RotateTowardsMouse();

        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void RotateTowardsMouse()
    {
        // Cast a ray from the camera to where the mouse is
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

        // Assume your player stands on the ground plane 
        Plane groundPlane = new Plane(Vector3.up, Vector3.zero);

        if (groundPlane.Raycast(ray, out float distance))
        {
            Vector3 targetPoint = ray.GetPoint(distance);
            Vector3 direction = targetPoint - transform.position;
            direction.y = 0f; // ignore vertical difference

            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Lerp(
                    transform.rotation,
                    targetRotation,
                    rotationSpeed * Time.deltaTime
                );
            }
        }
    }

    void Shoot()
    {
        if (fireballPrefab == null || firePoint == null) return;

        GameObject fireball = Instantiate(fireballPrefab, firePoint.position, firePoint.rotation);
        Rigidbody rb = fireball.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.velocity = firePoint.forward * fireForce;
        }

        //Destroy fireball after 5 sec
        Destroy(fireball, 5f);
    }
}
