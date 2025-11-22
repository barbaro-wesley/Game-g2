using System.Collections.Generic;
using UnityEngine;

public class NPC : MonoBehaviour
{
    [Header("Movimento")]
    public float speed;
    private float initialSpeed;

    private int index;
    private Animator anim;
    public List<Transform> paths = new List<Transform>();

    private Vector2 _currentDirection;

    // 🔥 PROPRIEDADE PARA NÃO QUEBRAR SEU NPC_DIALOGUE
    public Vector2 currentDirection
    {
        get { return _currentDirection; }
        set { _currentDirection = value; }
    }

    [Header("Combate")]
    public float attackDistance = 1.2f;
    public int damage = 1;
    public float attackCooldown = 1f;
    private float nextAttackTime;
    public Transform attackPoint;
    public float attackRange = 0.75f;
    public LayerMask playerLayers;

    private Transform player;
    private PlayerHealth playerHealth;
    private Health playerHealthGeneric;

    void Start()
    {
        initialSpeed = speed;
        anim = GetComponent<Animator>();

        // garante que o player existe
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            player = p.transform;
            playerHealth = p.GetComponent<PlayerHealth>();
            playerHealthGeneric = p.GetComponent<Health>();
        }
        else
        {
            Debug.LogWarning("NPC não encontrou objeto com tag Player.");
        }
    }

    void Update()
    {
        if (player == null) return;

        // Se o diálogo estiver ativo, NPC fica parado
        if (DialogueControl.instance != null && DialogueControl.instance.IsShowing)
        {
            speed = 0f;
            anim.SetBool("isWalking", false);
            return;
        }

        float distance = Vector2.Distance(transform.position, player.position);

        // Se o player estiver perto, atacar
        if (distance <= attackDistance)
        {
            AttackPlayer();
        }
        else
        {
            if (paths.Count > 0)
                Patrol();
            else
                ChasePlayer();
        }
    }

    void Patrol()
    {
        speed = initialSpeed;
        anim.SetBool("isWalking", true);

        transform.position = Vector2.MoveTowards(
            transform.position,
            paths[index].position,
            speed * Time.deltaTime
        );

        if (Vector2.Distance(transform.position, paths[index].position) < 0.1f)
        {
            index = Random.Range(0, paths.Count);
        }

        // atualiza direção
        _currentDirection = paths[index].position - transform.position;

        if (_currentDirection.x > 0)
            transform.eulerAngles = new Vector2(0, 0);
        else if (_currentDirection.x < 0)
            transform.eulerAngles = new Vector2(0, 180);
    }

    void AttackPlayer()
    {
        anim.SetBool("isWalking", false);

        // vira para o player
        if (player.position.x > transform.position.x)
            transform.eulerAngles = new Vector2(0, 0);
        else
            transform.eulerAngles = new Vector2(0, 180);

        if (Time.time >= nextAttackTime)
        {
            bool hasAttack = false;
            if (anim != null)
            {
                foreach (var p in anim.parameters)
                {
                    if (p.name == "Attack" && p.type == AnimatorControllerParameterType.Trigger)
                    {
                        hasAttack = true; break;
                    }
                }
                if (hasAttack) anim.SetTrigger("Attack");
            }

            if (playerHealthGeneric != null) playerHealthGeneric.TakeDamage(damage);
            else if (playerHealth != null) playerHealth.TakeDamage(damage);

            StartCoroutine(SwingWindow());

            nextAttackTime = Time.time + attackCooldown;
        }
    }

    void ChasePlayer()
    {
        speed = initialSpeed;
        anim.SetBool("isWalking", true);
        transform.position = Vector2.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
    }

    System.Collections.IEnumerator SwingWindow()
    {
        var hitboxes = GetComponentsInChildren<AxeHitbox>(true);
        for (int i = 0; i < hitboxes.Length; i++)
        {
            var col = hitboxes[i].GetComponent<Collider2D>();
            if (col != null) col.enabled = true;
        }
        yield return new WaitForSeconds(0.15f);
        for (int i = 0; i < hitboxes.Length; i++)
        {
            var col = hitboxes[i].GetComponent<Collider2D>();
            if (col != null) col.enabled = false;
        }
    }
}
