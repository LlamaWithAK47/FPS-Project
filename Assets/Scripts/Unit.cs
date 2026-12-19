using UnityEngine;

public class Unit : MonoBehaviour
{
    public int health;
    public int maxHealth;

    public bool isKillable;
    public GameObject deathEffectPrefab;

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
            health = 0;
            if (isKillable)
            {
                Instantiate(deathEffectPrefab, transform.position, Quaternion.identity);
                Destroy(gameObject);
            }

        }
    }
}
