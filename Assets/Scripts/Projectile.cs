using UnityEngine;

public class Projectile : MonoBehaviour
{
    public string targetTag;
    public int damage;

    public float destroyTime;

    private void Start()
    {
        Destroy(gameObject, destroyTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(targetTag))
        {
            Debug.Log("Projectile hits target");
            Unit unitScript = other.GetComponent<Unit>();
            unitScript.GetHit(damage);

            Destroy(gameObject);
        }
    }
}
