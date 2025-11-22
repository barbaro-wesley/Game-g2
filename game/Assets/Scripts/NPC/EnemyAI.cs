using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [SerializeField] float aggroRange = 5f;
    [SerializeField] float stopDistance = 1f;
    [SerializeField] float moveSpeed = 2f;
    [SerializeField] int damage = 1;
    [SerializeField] float attackRate = 1f;
    Transform target;
    Health targetHealth;
    PlayerHealth targetPlayerHealth;
    float nextAttackTime;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            target = playerObj.transform;
            targetHealth = playerObj.GetComponent<Health>();
            if (targetHealth == null) targetPlayerHealth = playerObj.GetComponent<PlayerHealth>();
        }
    }

    void Update()
    {
        if (target == null || (targetHealth == null && targetPlayerHealth == null)) return;
        Vector3 dir = target.position - transform.position;
        float dist = dir.magnitude;
        if (dist <= aggroRange)
        {
            if (dist > stopDistance)
            {
                float step = moveSpeed * Time.deltaTime;
                transform.position += dir.normalized * step;
            }
            else
            {
                if (Time.time >= nextAttackTime)
                {
                    nextAttackTime = Time.time + 1f / attackRate;
                    if (targetHealth != null) targetHealth.TakeDamage(damage);
                    else if (targetPlayerHealth != null) targetPlayerHealth.TakeDamage(damage);
                }
            }
        }
    }
}