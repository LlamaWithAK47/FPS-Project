using UnityEngine;

public class Timmy : MonoBehaviour
{
    private Unit unitScript;
    private Animator animator;

    public float attackCooldown;
    private float attackCounter;

    public GameObject projectilePrefab;

    public Transform handTransform;

    public float throwForce;

    private Rigidbody projectileRb;

    private Transform playerTransform;

    private bool isDead;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        attackCounter = 0.0f;
        isDead = false;

        animator = GetComponent<Animator>();
        unitScript = GetComponent<Unit>();
    }

    // Update is called once per frame
    void Update()
    {
        if (attackCounter < attackCooldown)
        {
            attackCounter += Time.deltaTime;
        }

        if (!isDead && unitScript.health <= 0)
        {
            isDead = true;
            animator.Play("Timmy_Death");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerTransform = other.transform;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (!isDead)
        {
            if (other.CompareTag("Player"))
            {
                if (attackCounter > attackCooldown)
                {
                    attackCounter = 0.0f;

                    Vector3 lookAtPoint = new Vector3(other.transform.position.x, transform.position.y, other.transform.position.z);

                    transform.LookAt(lookAtPoint);

                    animator.Play("Timmy_Attack");
                }
            }
        }
      

    }

    public void SpawnProjectile()
    {
        //Spawn the baseball and save the rigidbody
        projectileRb = Instantiate(projectilePrefab, handTransform.position, Quaternion.identity).GetComponent<Rigidbody>();

        projectileRb.transform.parent = handTransform;

        //Place the baseball at the exact point
        projectileRb.transform.localPosition = Vector3.zero;

        //Disable projectile physics
        projectileRb.isKinematic = true;

        //Stop movement of projectile
        projectileRb.linearVelocity = Vector3.zero;

    }

    public void ThrowProjectile()
    {
        //Unparent the projectile
        projectileRb.transform.parent = null;

        //Enable projectile physics
        projectileRb.isKinematic = false;

        //Find the direction to the player
        Vector3 projectileDirection = (playerTransform.position - projectileRb.transform.position).normalized;

        //Apply force
        projectileRb.linearVelocity = throwForce * projectileDirection;

    }
}
