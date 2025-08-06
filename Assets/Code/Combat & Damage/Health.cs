using UnityEngine;

public class Health : MonoBehaviour
{
    public float maxHP;
    public float currentHP;
    private Death deathComponent;
    private Pawn pawn;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Get DeathComponent
        deathComponent = GetComponent<Death>();

        //Start full HP
        currentHP = maxHP;

        //Get pawn component
        pawn = GetComponent<Pawn>();
    }

    //Take Damage
    public void TakeDamage(float damage)
    {
        if (!pawn.shieldActive)
        {
            //Subtract HP
            currentHP -= damage;

            //Value bounds
            currentHP = Mathf.Clamp(currentHP, 0, maxHP);
        }

        //Kill at 0
        if (currentHP <= 0)
        {
            deathComponent.Die();
        }

    }

    public void HealDamage(float heal)
    {
        //Subtract HP
        currentHP += heal;

        //Value bounds
        currentHP = Mathf.Clamp(currentHP, 0, maxHP);
    }
}
