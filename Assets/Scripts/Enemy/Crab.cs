using UnityEngine;
using System.Collections;

public class Crab : EnemyBase
{
    [Header("Basic Enemy Gimmick")]
    private bool hasTriggeredInvincibility = false;
    private bool isCurrentlyInvincible = false;
    private SpriteRenderer sr;

    protected override void Start()
    {
        // base.Start() ensures pathfinding and health setup still happens
        base.Start(); 
        sr = GetComponent<SpriteRenderer>();
    }

    // This "overrides" the damage logic in EnemyBase
    public override void TakeDamage(float damage)
    {
        // 1. If the shield is up, ignore the hit entirely
        if (isCurrentlyInvincible) 
        {
            Debug.Log("Hit ignored! Enemy is invincible.");
            return;
        }

        // 2. Actually take the damage using the original "recipe"
        base.TakeDamage(damage);

        // 3. If this is the first time we were hit, trigger the 3-second shield
        if (!hasTriggeredInvincibility)
        {
            hasTriggeredInvincibility = true;
            StartCoroutine(InvincibilityRoutine());
        }
    }

    private IEnumerator InvincibilityRoutine()
    {
        isCurrentlyInvincible = true;

        // Visual feedback: Make the enemy blue and semi-transparent
        if (sr != null) sr.color = new Color(0.5f, 0.5f, 1f, 0.5f);

        // Wait for exactly 3 seconds
        yield return new WaitForSeconds(3f);

        isCurrentlyInvincible = false;

        // Visual feedback: Back to normal
        if (sr != null) sr.color = Color.white;
    }
}