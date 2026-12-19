using UnityEngine;

public class DamagingEffect : MonoBehaviour
{
    public int damage;
    public string targetTag;

    public float damageRange;

    public float lifeTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, damageRange);
        foreach(Collider collider in colliders)
        {
            if (collider.CompareTag(targetTag))
            {
                collider.GetComponent<Unit>().GetHit(damage);
            }
        }

        Destroy(gameObject, lifeTime);
    }


}
