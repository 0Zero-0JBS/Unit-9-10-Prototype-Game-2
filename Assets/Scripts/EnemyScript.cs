using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    [Header("Enemy Mechanics")]
    [SerializeField] private float enemySpeed = 7;
    [SerializeField] private int enemyMaxHealth = 35;
    [SerializeField] private int enemyDamage = 5;
    private int enemyCurrentHealth;
    
    private Rigidbody2D rb;
    private float direction = 1f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemyCurrentHealth = enemyMaxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void EnemySpawn()
    {

    }

    public void EnemyMovement()
    {

    }

    public void EnemyTakeDamage(int damageTaken)
    {
        enemyCurrentHealth -= damageTaken;

        if (enemyCurrentHealth <= 0)
        {

        }
    }
}
