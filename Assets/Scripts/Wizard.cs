using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Wizard : MonoBehaviour
{
    private Unit unitScript;
    private Animator animator;
    private Rigidbody rb;

    public float stopDistance;

    public float moveSpeed;

    public GameObject lightningSpawnerPrefab;

    public GameObject leftHandLightning;
    public GameObject rightHandLightning;

    public LayerMask platformLayer;

    public Vector3 initialPosition;
    public float areaSize;

    public Transform[] flameAttackPositions;
    public GameObject flamesHolder;
    public float flameDuration;

    public GameObject leftHandFlame;
    public GameObject rightHandFlame;

    public GameObject timmyPrefab;
    public GameObject teleportEffectPrefab;

    private Coroutine behaviourCoroutine;

    public GameObject canvas;
    public Slider healthSlider;

    private bool isDead;

    [SerializeField]
    private Player playerScript;

    //UI
    public GameObject gameWonPanel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isDead = false;
        initialPosition = transform.position;

        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
        unitScript = GetComponent<Unit>();

        healthSlider.maxValue = unitScript.maxHealth;
        healthSlider.value = healthSlider.maxValue;
    }

    private void Update()
    {
        //If health is bigger than 0
        if(unitScript.health > 0)
        {
            //If slider is not updated
            if (healthSlider.value != unitScript.health)
            {
                //Update health slider
                healthSlider.value = unitScript.health;
            }
        }
        //If health is lower than 0
        else if(!isDead)
        {
            //Stop behaviour
            StopBehaviour();

            isDead = true;

            //Disable UI
            canvas.SetActive(false);

            //Play death animation
            animator.Play("Wizard_Death");

            gameWonPanel.SetActive(true);

            playerScript.OnDeathStuff();
            //Time.timeScale = 0.0f;
        }

    }

    public void StartBehaviour()
    {
        if (!isDead)
        {
            if (behaviourCoroutine == null)
            {
                canvas.SetActive(true);
                behaviourCoroutine = StartCoroutine(AllBehaviours());
            }
        }

    }
    public void StopBehaviour()
    {
        if (!isDead)
        {
            if (behaviourCoroutine != null)
            {
                canvas.SetActive(false);

                StopCoroutine(behaviourCoroutine);
                behaviourCoroutine = null;

                rb.linearVelocity = Vector3.zero;
                animator.Play("Wizard_Idle");

                leftHandFlame.SetActive(false);
                rightHandFlame.SetActive(false);
                leftHandLightning.SetActive(false);
                rightHandLightning.SetActive(false);
                flamesHolder.SetActive(false);
            }
        }
       
    }
    public void EnableFlames()
    {
        if (!flamesHolder.activeSelf) { }
            flamesHolder.SetActive(true);
    }

    public void SpawnTimmy()
    { 
        //Create a random offset
        float x = Random.Range(-areaSize, areaSize);
        float y = initialPosition.y + 5.0f;
        float z = Random.Range(-areaSize, areaSize);

        Vector3 offset = new Vector3(x, y, z);

        Instantiate(timmyPrefab, initialPosition + offset, Quaternion.identity);
        Instantiate(teleportEffectPrefab, transform.position + transform.right * 2.0f, Quaternion.identity);

        //Create a random offset
        x = Random.Range(-areaSize, areaSize);
        y = initialPosition.y + 5.0f;
        z = Random.Range(-areaSize, areaSize);

        offset = new Vector3(x, y, z);

        Instantiate(timmyPrefab, transform.position - transform.right * 2.0f, Quaternion.identity);
        Instantiate(teleportEffectPrefab, transform.position - transform.right * 2.0f, Quaternion.identity);
    }

    IEnumerator AllBehaviours()
    {
        while (true)
        {
            ////////////////FLAME ATTACK

            //Random index for the position
            int randomIndex = Random.Range(0, flameAttackPositions.Length);

            //Create the target position
            Vector3 targetPosition = flameAttackPositions[randomIndex].position;
            targetPosition.y = transform.position.y;

            //Calculate move direction
            Vector3 moveDirection = (targetPosition - transform.position).normalized;


            //Rotate towards point
            transform.LookAt(targetPosition);

            //Play the run animation
            animator.Play("Wizard_Run");

            float distanceToTarget = Vector3.Distance(targetPosition, transform.position);

            while (distanceToTarget > stopDistance)
            {
                distanceToTarget = Vector3.Distance(targetPosition, transform.position);

                Debug.Log("Wizard's distance to target is: " + distanceToTarget.ToString());

                //Set the velocity of the rigidbody
                rb.linearVelocity = moveSpeed * moveDirection;

                yield return null;
            }

            Debug.Log("Wizard reaches target point.");

            //Look towards initial position
            transform.LookAt(initialPosition);

            //Stop movement
            rb.linearVelocity = Vector3.zero;

            //Play the flame attack animation
            animator.Play("Wizard_FlameAttack");

            //Activate flame in hands effect
            leftHandFlame.SetActive(true);
            rightHandFlame.SetActive(true);

            //Wait some time
            yield return new WaitForSeconds(flameDuration);

            //Disable flame in hands effect
            leftHandFlame.SetActive(false);
            rightHandFlame.SetActive(false);

            animator.Play("Wizard_Idle");

            flamesHolder.SetActive(false);

            yield return new WaitForSeconds(1.0f);

            ////////////////TIMMY SPAWN
            Instantiate(teleportEffectPrefab, transform.position, Quaternion.identity);

            transform.position = initialPosition;

            Instantiate(teleportEffectPrefab, transform.position, Quaternion.identity);


            yield return new WaitForSeconds(1.0f);

            animator.Play("Wizard_SpawnTimmy");

            yield return new WaitForSeconds(2.0f);

            ///////// LIGHTNING ATTACK


            animator.Play("Wizard_LightningAttack");

            leftHandLightning.SetActive(true);
            rightHandLightning.SetActive(true);

            yield return new WaitForSeconds(3.2f);

            leftHandLightning.SetActive(false);
            rightHandLightning.SetActive(false);

            //Number of attakcs
            int nrAttacks = 15;

            //Wait time between attacks
            float waitTime = 0.1f;

            //For each attack
            for (int i = 0; i < nrAttacks; i++)
            {
                //Create a random offset
                float x = Random.Range(-areaSize, areaSize);
                float y = initialPosition.y + 5.0f;
                float z = Random.Range(-areaSize, areaSize);

                Vector3 offset = new Vector3(x, y, z);

                //Create the raycast start position
                Vector3 raycastPosition = initialPosition + offset;

                //Raycast to the floor
                if (Physics.Raycast(raycastPosition, Vector3.down, out RaycastHit hit, Mathf.Infinity, platformLayer))
                {
                    //Get the collision point
                    Vector3 hitPoint = hit.point;

                    //Spawn point slightly above the collision point
                    Vector3 spawnPosition = hitPoint + 0.05f * Vector3.up;

                    //Spawn the attack
                    Instantiate(lightningSpawnerPrefab, spawnPosition, lightningSpawnerPrefab.transform.rotation);
                }

                //Wait some time in between attacks
                yield return new WaitForSeconds(waitTime);
            }

            yield return new WaitForSeconds(1.5f);
        }
    }
    IEnumerator FlameAttack()
    {
        //Stop distance
        float stopDistance = 0.1f;

        //Random index for the position
        int randomIndex = Random.Range(0, flameAttackPositions.Length);

        //Create the target position
        Vector3 targetPosition = flameAttackPositions[randomIndex].position;
        targetPosition.y = transform.position.y;

        //Calculate move direction
        Vector3 moveDirection = (targetPosition - transform.position).normalized;


        //Rotate towards point
        transform.LookAt(targetPosition);

        //Play the run animation
        animator.Play("Wizard_Run");

        float distanceToTarget = Vector3.Distance(targetPosition, transform.position);

        while(distanceToTarget > stopDistance)
        {
            distanceToTarget = Vector3.Distance(targetPosition, transform.position);

            //Set the velocity of the rigidbody
            rb.linearVelocity = moveSpeed * moveDirection;

            yield return null;
        }

        Debug.Log("Wizard reaches target point.");

        //Look towards initial position
        transform.LookAt(initialPosition);

        //Stop movement
        rb.linearVelocity = Vector3.zero;

        //Play the flame attack animation
        animator.Play("Wizard_FlameAttack");

        //Activate flame in hands effect
        leftHandFlame.SetActive(true);
        rightHandFlame.SetActive(true);

        //Wait some time
        yield return new WaitForSeconds(flameDuration);

        //Disable flame in hands effect
        leftHandFlame.SetActive(false);
        rightHandFlame.SetActive(false);

        animator.Play("Wizard_Idle");

        flamesHolder.SetActive(false);

        yield return new WaitForSeconds(1.0f);

        ////////////////TIMMY SPAWN
        Instantiate(teleportEffectPrefab, transform.position, Quaternion.identity);

        transform.position = initialPosition;

        Instantiate(teleportEffectPrefab, transform.position, Quaternion.identity);


        yield return new WaitForSeconds(1.0f);

        animator.Play("Wizard_SpawnTimmy");

        yield return new WaitForSeconds(2.0f);

       
        
    }

    IEnumerator LightningAttack()
    {
        animator.Play("Wizard_LightningAttack");

        leftHandLightning.SetActive(true);
        rightHandLightning.SetActive(true);

        yield return new WaitForSeconds(3.2f);

        leftHandLightning.SetActive(false);
        rightHandLightning.SetActive(false);

        //Number of attakcs
        int nrAttacks = 15;

        //Wait time between attacks
        float waitTime = 0.1f;

        //For each attack
        for(int i = 0; i < nrAttacks; i++)
        {
            //Create a random offset
            float x = Random.Range(-areaSize, areaSize);
            float y = initialPosition.y + 5.0f;
            float z = Random.Range(-areaSize, areaSize);

            Vector3 offset = new Vector3(x,y,z);

            //Create the raycast start position
            Vector3 raycastPosition = initialPosition + offset;

            //Raycast to the floor
            if (Physics.Raycast(raycastPosition, Vector3.down, out RaycastHit hit, Mathf.Infinity, platformLayer))
            {
                //Get the collision point
                Vector3 hitPoint = hit.point;

                //Spawn point slightly above the collision point
                Vector3 spawnPosition = hitPoint + 0.05f * Vector3.up;

                //Spawn the attack
                Instantiate(lightningSpawnerPrefab, spawnPosition, lightningSpawnerPrefab.transform.rotation);
            }

            //Wait some time in between attacks
            yield return new WaitForSeconds(waitTime);
        }
    }
}
