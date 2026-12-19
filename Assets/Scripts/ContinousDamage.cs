using UnityEngine;

public class ContinousDamage : MonoBehaviour
{
    public int damage;
    public string targetTag;

    public float attackCooldown;
    private float attackCounter;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        attackCounter = 0.0f;
    }

    // Update is called once per frame
    void Update()
    {
        if(attackCounter < attackCooldown)
        {
            attackCounter += Time.deltaTime;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if(other.tag == targetTag)
        {
            attackCounter = 0.0f;
            Unit unitScript = other.GetComponent<Unit>();
            unitScript.GetHit(damage);
        }
    }
}
