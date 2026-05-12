/*using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    public NavMeshAgent agent;          // Düşmanın hareket bileşeni
    public Transform player;            // Oyuncunun pozisyonu
    public LayerMask groundLayer, playerLayer;

    // Durumlar
    public float sightRange = 10f;      // Görüş mesafesi
    public float attackRange = 2f;      // Saldırı mesafesi
    public bool playerInSightRange, playerInAttackRange;

    private void Awake()
    {
        player = GameObject.Find("Player").transform;
        agent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        // Oyuncunun, düşmanın menzilinde olup olmadığını kontrol et.
        playerInSightRange = Physics.CheckSphere(transform.position, sightRange, playerLayer);
        playerInAttackRange = Physics.CheckSphere(transform.position, attackRange, playerLayer);

        if (!playerInSightRange && !playerInAttackRange) Bekle();        // Bekleme Durumu
        if (playerInSightRange && !playerInAttackRange) Kovala();        // Kovalamaca Durumu
        if (playerInAttackRange && playerInSightRange) Saldir();         // Saldırı Durumu
    }

    private void Kovala()
    {
        agent.SetDestination(player.position);
    }

    private void Bekle()
    {
        // Buraya bekleme anında yapılacakları ekleyebilirsin.
    }

    private void Saldir()
    {
        // Buraya saldırı mekaniğini ekleyebilirsin.
    }
}*/