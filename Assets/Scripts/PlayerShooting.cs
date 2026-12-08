using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float fireRate = 0.3f;

    private float nextFireTime;

    void Update()
    {
        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        Vector3 mousePosition =
            Camera.main.ScreenToWorldPoint(Input.mousePosition);

        Vector2 direction =
            ((Vector2)mousePosition - (Vector2)transform.position).normalized;

        GameObject bullet = Instantiate(
            bulletPrefab,
            transform.position + (Vector3)(direction * 0.6f),
            Quaternion.identity
        );

        bullet.GetComponent<BulletMovement>().Shoot(direction);
    }
}