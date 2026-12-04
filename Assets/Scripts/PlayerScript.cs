using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{
    [Header("Player Mechanics")]
    [SerializeField] private float movementSpeed = 10;
    [SerializeField] private int maxHealth = 100;
    private int currentHealth;
    int lives = 3;
    
    [Header("Touchscreen Settings")]
    [SerializeField] private InputActionReference moveActionToUse;
    [SerializeField] private float stickSpeed;
    
    private Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 moveDirection = moveActionToUse.action.ReadValue<Vector2>();
        transform.Translate(moveDirection * stickSpeed * Time.deltaTime);
    }

    public void PlayerMovement()
    {
        
    }

    public void PlayerSurvival()
    {

    }

    public void PlayerTakeDamage(int damageTaken)
    {
        currentHealth -= damageTaken;

        if (currentHealth <= 0)
        {
            Debug.Log("Player Died!");
            
        }
    }
}
