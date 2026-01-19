using UnityEngine;

public class EnemyAnimator : MonoBehaviour
{
    private Animator animator;
    private bool isAttacking = false;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void PlayAttack()
    {
        if (animator == null || isAttacking)
            return;

        animator.SetTrigger("Attack");
        StartCoroutine(AttackCooldown());
    }

    private System.Collections.IEnumerator AttackCooldown()
    {
        isAttacking = true;
        yield return new WaitForSeconds(0.8f); // длительность атаки
        isAttacking = false;
    }
}
