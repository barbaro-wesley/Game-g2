using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class AxeHitbox : MonoBehaviour
{
    [SerializeField] LayerMask enemyLayers;
    HashSet<Health> hitThisSwing = new HashSet<Health>();
    PlayerCombat ownerCombat;
    Collider2D col;

    void Awake()
    {
        col = GetComponent<Collider2D>();
        if (col == null) col = gameObject.AddComponent<BoxCollider2D>();
        if (col != null) col.isTrigger = true;
        ownerCombat = GetComponentInParent<PlayerCombat>();
        if (ownerCombat != null && enemyLayers.value == 0)
            enemyLayers = ownerCombat.EnemyLayers;
    }

    void OnEnable()
    {
        hitThisSwing.Clear();
    }

    void TryHit(Collider2D other)
    {
        if (enemyLayers.value != 0)
        {
            if (((1 << other.gameObject.layer) & enemyLayers.value) == 0) return;
        }
        Health h = other.GetComponent<Health>();
        if (h == null) h = other.GetComponentInParent<Health>();
        if (h == null) return;
        if (hitThisSwing.Contains(h)) return;
        int dmg = ownerCombat != null ? ownerCombat.Damage : 1;
        h.TakeDamage(dmg);
        hitThisSwing.Add(h);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        TryHit(other);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        TryHit(other);
    }
}