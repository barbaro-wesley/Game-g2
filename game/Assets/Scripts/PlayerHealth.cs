using UnityEngine;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 5;
    public int currentHealth;

    private Animator anim;
    private bool isInvincible;

    void Start()
    {
        currentHealth = maxHealth;
        anim = GetComponent<Animator>();
    }

    public void TakeDamage(int dmg)
    {
        if (isInvincible) return;

        currentHealth -= dmg;
        if (anim != null)
        {
            bool hasHit = false;
            foreach (var p in anim.parameters)
            {
                if (p.name == "Hit" && p.type == AnimatorControllerParameterType.Trigger)
                {
                    hasHit = true; break;
                }
            }
            if (hasHit) anim.SetTrigger("Hit");
        }

        StartCoroutine(InvincibleTime());
    }

    IEnumerator InvincibleTime()
    {
        isInvincible = true;
        yield return new WaitForSeconds(0.5f);
        isInvincible = false;
    }
}
