using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [SerializeField] int damage = 1;
    [SerializeField] float attackRate = 1f;
    [SerializeField] Transform attackPoint;
    [SerializeField] float attackRange = 0.75f;
    [SerializeField] LayerMask enemyLayers;
    float nextAttackTime;
    Animator animator;

    public int Damage => damage;
    public LayerMask EnemyLayers => enemyLayers;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (Time.time >= nextAttackTime && (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.J)))
        {
            nextAttackTime = Time.time + 1f / attackRate;
            Attack();
        }
    }

    void Attack()
    {
        if (animator != null)
        {
            bool hasFloat = false;
            foreach (var p in animator.parameters)
            {
                if (p.name == "transition" && p.type == AnimatorControllerParameterType.Float)
                {
                    hasFloat = true; break;
                }
            }
            if (hasFloat) animator.SetFloat("transition", 3f);
        }
        Vector3 center = attackPoint != null ? attackPoint.position : transform.position;
        Collider2D[] hits = enemyLayers.value != 0 ? Physics2D.OverlapCircleAll(center, attackRange, enemyLayers) : Physics2D.OverlapCircleAll(center, attackRange);
        for (int i = 0; i < hits.Length; i++)
        {
            var h = hits[i].GetComponent<Health>();
            if (h == null) h = hits[i].GetComponentInParent<Health>();
            if (h != null) h.TakeDamage(damage);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 center = attackPoint != null ? attackPoint.position : transform.position;
        Gizmos.DrawWireSphere(center, attackRange);
    }
}