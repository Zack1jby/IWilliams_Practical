using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public abstract class Enemy : MonoBehaviour
{
    [SerializeField] protected GameObject player;
    protected NavMeshAgent navAgent;

    [SerializeField] protected int maxHealth = 20;
    protected int currentHealth;
    [SerializeField] protected int attackDamage = 20;
    [SerializeField] protected int movementSpeed = 20;
    [SerializeField] protected int scoreValue = 20;

    private void Awake()
    {
        navAgent = GetComponent<NavMeshAgent>();
        navAgent.speed = movementSpeed;
        currentHealth = maxHealth;
    }

    private void Update()
    {
        navAgent.SetDestination(player.transform.position);
    }

    private void OnCollisionEnter(Collision collision)
    {
        
    }

    public void TakeDamage(int damageTaken)
    {
        currentHealth = Mathf.Clamp(currentHealth - damageTaken, 0, maxHealth);
    }
}
