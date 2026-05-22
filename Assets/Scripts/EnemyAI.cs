using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour, IDamageable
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

    public float maxHealth = 25f;
    private float currentHealth;

    public float dissolveDuration = 2f;
    private Material dissolveMaterial;
    private bool isDissolving = false;

    public int scoreValue = 100;

    [Header("Sound Effects")]
    [SerializeField] private AudioSource footstepAudio;
    [SerializeField] private float footstepInterval = 0.5f;
    private float footstepTimer = 0f;

    public event System.Action OnEnemyDeath;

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

        currentHealth = maxHealth;

        SkinnedMeshRenderer renderer = GetComponent<SkinnedMeshRenderer>();
        if (renderer != null)
        {
            dissolveMaterial = renderer.material;
            dissolveMaterial.SetFloat("_DissolveAmount", 0f);
        }

    }

    private void Update()
    {
        if (isDissolving) return;

        playerInSightRange = Physics.CheckSphere(transform.position, sightRange, playerLayer);
        playerInAttackRange = Physics.CheckSphere(transform.position, attackRange, playerLayer);

        UpdateAnimations();

        if (!playerInSightRange && !playerInAttackRange) Bekle();
        if (playerInSightRange && !playerInAttackRange) Kovala();
        if (playerInAttackRange && playerInSightRange) Saldir();

        HandleFootstepSound();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.gameObject.layer == LayerMask.NameToLayer("Player"))
            FindAnyObjectByType<RB_FPSController>()?.Die();
    }

    void HandleFootstepSound() 
    { 
        if (isDissolving) return;
        bool isMoving = agent.velocity.magnitude > 0.2f;
        if (isMoving && footstepAudio != null)
        {
            footstepTimer += Time.deltaTime;
            if (footstepTimer >= footstepInterval)
            {
                footstepTimer = 0f;
                footstepAudio.Play();
            }
        }
        else
            footstepTimer = 0f;
    }
    

    private void UpdateAnimations() 
    { 
        float speedPercent = agent.velocity.magnitude / agent.speed;
        animator.SetFloat(animIDSpeed, speedPercent, 0.1f, Time.deltaTime);
    }

    private IEnumerator DissolveCoroutine() { 
        isDissolving = true;
        float elapsed = 0f;
        float duration = dissolveDuration;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float value = Mathf.Lerp(0f, 1f, elapsed / duration);
            if (dissolveMaterial != null)
                dissolveMaterial.SetFloat("_DissolveAmount", value);
            yield return null;
        }
        Destroy(gameObject);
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
            animator.SetTrigger(animIDAttack);
    }

    public void TakeDamage(float damage)
    {
        if (isDissolving) return;
        currentHealth -= damage;
        if (currentHealth <= 0f)
            Die();
    }

    public void Die()
    {
        if (isDissolving) return;
        Collider[] colliders = GetComponentsInChildren<Collider>();
        foreach (Collider col in colliders)
            col.enabled = false;
        if (GameManager.Instance != null)
            GameManager.Instance.AddScore(scoreValue);
        isDissolving=true;
        agent.isStopped = true;
        this.enabled = false;
        if (animator != null)
            animator.SetFloat(animIDSpeed, 0f);
        StartCoroutine(DissolveCoroutine());

        if (OnEnemyDeath != null)
            OnEnemyDeath();
    }
}