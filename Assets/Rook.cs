using UnityEngine;

public class Rook : MonoBehaviour
{
    public float range = 10f;
    public float cd = 0.2f;

    public GameObject bulletPrefab;
    public Transform firePoint;

    private float nextFireTime;

    void Update()
    {
        if (Time.time < nextFireTime) return;

        Transform target = FindEnemy();
        if (target != null)
        {
            Shoot(target);
            nextFireTime = Time.time + cd;
        }
    }

    Transform FindEnemy()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, range);

        Transform closest = null;
        float minDist = Mathf.Infinity;

        foreach (var col in colliders)
        {
            if (!col.CompareTag("Enemy")) continue;

            float dist = Vector2.Distance(transform.position, col.transform.position);

            if (dist < minDist)
            {
                minDist = dist;
                closest = col.transform;
            }
        }

        return closest;
    }

    void Shoot(Transform target)
    {
        if (bulletPrefab == null || firePoint == null) return;

        GameObject b = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        b.GetComponent<Bullet>().Seek(target);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}