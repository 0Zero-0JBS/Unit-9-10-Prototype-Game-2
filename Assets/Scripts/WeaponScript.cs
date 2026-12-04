using Unity.VisualScripting;
using UnityEngine;

public class WeaponScript : MonoBehaviour
{
    [Header("Weapon Mechanics")]
    [SerializeField] private int weaponDamage = 12;
    [SerializeField] private int maxDurability = 60;
    [SerializeField] private float attackSpeed = 15;
    private int currentDurability;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentDurability = maxDurability;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void WeaponDealDamage()
    {
        if (currentDurability < weaponDamage)
        {
            currentDurability =- weaponDamage;
        }
    }

    public void ReducedDurability(int durabilityReduced)
    {
        maxDurability = durabilityReduced;
    }
}
