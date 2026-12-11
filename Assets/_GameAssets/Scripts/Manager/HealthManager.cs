using UnityEngine;

public class HealthManager : MonoBehaviour
{
   [SerializeField] private int maxHealth = 3;
   private int _currentHealth;
   
   void Start()
   {
       _currentHealth = maxHealth;
   }

   

   public int Damage(int damageAmount)
    {
        
        if (_currentHealth <= 0)
        {
             _currentHealth -= damageAmount;
             // Todo: Add damage feedback
            if(_currentHealth <= 0)
            {
                //Todo: Handle player death
            }
        }
        return _currentHealth;
    }

    public int Heal(int healAmount)
    {
        if (_currentHealth < maxHealth)
        {
            _currentHealth += healAmount;
            if (_currentHealth > maxHealth)
            {
                _currentHealth = maxHealth;
            }
        }
        return _currentHealth;
    }
}
