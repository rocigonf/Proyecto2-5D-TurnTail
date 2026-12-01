using UnityEngine;

[RequireComponent(typeof(Animator))]
public class CharacterAnimation : MonoBehaviour
{
    [SerializeField] float moveThreshold = 0.1f;
    [SerializeField] float dampTime = 0.1f;

    Animator animator;

    int IsShootingHash = Animator.StringToHash("isShooting");
    int HurtHash = Animator.StringToHash("isHurt");
    int VictoryHash = Animator.StringToHash("hasVictory");

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void PlayShoot()
    {
        animator.SetTrigger(IsShootingHash);
    }

    public void PlayHurt()
    {
        // Cancel pending actions so they don't shoot right after being hurt
        animator.ResetTrigger(IsShootingHash);
        animator.SetTrigger(HurtHash);
    }

    public void PlayVictory()
    {
        animator.SetTrigger(VictoryHash);
    }
}