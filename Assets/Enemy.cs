using UnityEngine;
using System.Collections.Generic;

public class Enemy : MonoBehaviour
{
    private static float bonusHp = 0;
    private static float bonusSpeed = 0;
    private static float bonusDamage = 0;

    [Header("Stats")]
    public float speed = 5;
    public float hp = 100;
    public float damage = 10;

    private List<Transform> routeWaypoints = new List<Transform>();
    private int currentTargetIndex = 0;
    private Spawner creatorSpawner;

    public static void ResetGlobalStats()
    {
        bonusHp = 0;
        bonusSpeed = 0;
        bonusDamage = 0;
    }

    public static void IncreaseGlobalStats(float hpUp, float speedUp, float damageUp)
    {
        bonusHp += hpUp;
        bonusSpeed += speedUp;
        bonusDamage += damageUp;
    }

    public void Setup(Transform p1, Transform p2, Spawner spawner)
    {
        creatorSpawner = spawner;
        currentTargetIndex = 0;

        routeWaypoints.Clear();
        if (p1 != null) routeWaypoints.Add(p1);
        if (p2 != null) routeWaypoints.Add(p2);
    }

    public void SetupRoute(List<Transform> points, Spawner spawner)
    {
        creatorSpawner = spawner;
        currentTargetIndex = 0;

        // IMPORTANT: copy list to avoid external modification bugs
        routeWaypoints = new List<Transform>(points);
    }

    void Start()
    {
        hp += bonusHp;
        speed += bonusSpeed;
        damage += bonusDamage;
    }

    void Update()
    {
        if (routeWaypoints != null && currentTargetIndex < routeWaypoints.Count)
        {
            MoveToTarget();
        }
    }

    private void MoveToTarget()
    {
        Transform targetPoint = routeWaypoints[currentTargetIndex];
        if (targetPoint == null)
        {
            currentTargetIndex++;
            return;
        }

        Vector2 currentPos = new Vector2(transform.position.x, transform.position.y);
        Vector2 targetPos = new Vector2(targetPoint.position.x, targetPoint.position.y);

        Vector2 nextPos = Vector2.MoveTowards(currentPos, targetPos, speed * Time.deltaTime);
        transform.position = new Vector3(nextPos.x, nextPos.y, transform.position.z);

        Vector2 direction = targetPos - currentPos;
        if (direction.sqrMagnitude > 0.01f)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }

        if (Vector2.Distance(currentPos, targetPos) < 0.1f)
        {
            currentTargetIndex++;

            if (currentTargetIndex >= routeWaypoints.Count)
            {
                ReachedFinish(targetPoint);
            }
        }
    }

    private void ReachedFinish(Transform finalPoint)
    {
        Base baseShield = finalPoint.GetComponent<Base>();
        if (baseShield == null)
            baseShield = FindFirstObjectByType<Base>();

        if (baseShield != null)
        {
            baseShield.TakeDamage(damage);
        }
        else
        {
            Debug.LogError("Base script not found in scene!");
        }

        Destroy(gameObject);
    }

    public void TakeDamage(float damageAmount)
    {
        hp -= damageAmount;
        if (hp <= 0) Die();
    }

    private void Die()
    {
        if (creatorSpawner != null)
            creatorSpawner.RegisterKill();

        Destroy(gameObject);
    }
}