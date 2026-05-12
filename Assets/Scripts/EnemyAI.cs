using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    public NavMeshAgent agent;
    public Transform player;
    public LayerMask groundLayer, playerLayer;
    public Animator animator;

    private int animIDSpeed;
    private int animIDAttack;

    public float sightRange = 10f;
    public float attackRange = 2f;
    public bool playerInSightRange, playerInAttackRange, isAttacking;

    private void Awake()
    {
        player = GameObject.Find("Player").transform;
        agent = GetComponent<NavMeshAgent>();

        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }

        animIDSpeed = Animator.StringToHash("Speed");
        animIDAttack = Animator.StringToHash("Attack");
    }

    private void Update()
    {
        playerInSightRange = Physics.CheckSphere(transform.position, sightRange, playerLayer);
        playerInAttackRange = Physics.CheckSphere(transform.position, attackRange, playerLayer);

        UpdateAnimations();

        if (!playerInSightRange && !playerInAttackRange) Bekle();
        if (playerInSightRange && !playerInAttackRange) Kovala();
        if (playerInAttackRange && playerInSightRange) Saldir();
    }

    private void UpdateAnimations() 
    { 
        float speedPercent = agent.velocity.magnitude / agent.speed;
        animator.SetFloat(animIDSpeed, speedPercent, 0.1f, Time.deltaTime);
    }

    private void Kovala()
    {
        agent.SetDestination(player.position);
    }

    private void Bekle()
    {
       
    }

    private void Saldir()
    {
        isAttacking = true;
        if (!isAttacking)
        {
            animator.SetTrigger(animIDAttack);
        }
    }
}