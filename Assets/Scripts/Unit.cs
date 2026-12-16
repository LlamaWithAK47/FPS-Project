using UnityEngine;

public class Unit : MonoBehaviour
{
    public int health;
    public int maxHealth;
   
    public void GetHit(int damage)
    {
        //If it doesnt kill
        if(health - damage > 0)
        {
            health -= damage;
        }
        //If it kills
        else
        {
            Destroy(gameObject);
        }
    }
}
