using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public abstract class Enemy : MonoBehaviour
{
    protected GameObject player;
    protected NavMeshAgent navAgent;

    [SerializeField] protected int maxHealth = 20;
    protected int currentHealth;
    [SerializeField] protected int attackDamage = 20;
    [SerializeField] protected int movementSpeed = 20;
    [SerializeField] protected int scoreValue = 20;

    protected void Awake()
    {
        player = GameObject.Find("Player");
        navAgent = GetComponent<NavMeshAgent>();
        navAgent.speed = movementSpeed;
        currentHealth = maxHealth;
    }

    protected void Update()
    {
        if (IsDead())
        {
            navAgent.enabled = false;
            ScoreManager.Instance.UpdateScore(scoreValue);
            Destroy(gameObject);
        }
        else 
        {
            navAgent.SetDestination(player.transform.position);
        }
    }

    protected virtual void OnCollisionEnter(Collision collision)
    {
        PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
        if(playerHealth != null)
        {
            playerHealth.TakeDamage(attackDamage);
            Destroy(gameObject);
        }
    }

    public void TakeDamage(int damageTaken)
    {
        currentHealth = Mathf.Clamp(currentHealth - damageTaken, 0, maxHealth);
    }

    protected bool IsDead()
    {
        return currentHealth <= 0;
    }
}
