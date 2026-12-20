using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class Player : MonoBehaviour
{
    [SerializeField]
    private Rigidbody rb;
    private Unit unitScript;

    private bool isDead;

    public float moveSpeed;
    public float walkSpeed;
    public float runSpeed;

    public float jumpForce;

    private float horizontalAxis;
    private float verticalsAxis;

    private bool isJumping;

    public float detectRange;
    public LayerMask interactableLayer;

    public Vector3 cameraTop;
    public Vector3 cameraBottom;

    private bool isCrouching;
    private bool isCrouched;

    public float crouchDuration;

    public Transform objectHolder;
    private Interactable pickedObject;

    public float throwForce;

    //UI
    public Transform cameraTransform;
    public GameObject eIcon;
    public TMP_Text interactionText;
    public Image middleCircle;

    public Color[] circleColors;

    public GameObject gameOverPanel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isCrouched = false;
        isCrouching = false;
        isJumping = false;
        isDead = false;

        unitScript = GetComponent<Unit>();
    }

    // Update is called once per frame
    void Update()
    {

        //Check if dead
        if(unitScript.health <= 0)
        {
            if (!isDead)
            {
                isDead = true;
                gameOverPanel.SetActive(true);
                //Time.timeScale = 0.0f;

                OnDeathStuff();
            }
        }

        //ASDW Input
        horizontalAxis = Input.GetAxis("Horizontal");
        verticalsAxis = Input.GetAxis("Vertical");

        //Jumping
        if (!isJumping)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                isJumping = true;
                rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
            }
        }

        //Run logic
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            moveSpeed = runSpeed; 
        }

        if (Input.GetKeyUp(KeyCode.LeftShift))
        {
            moveSpeed = walkSpeed;
        }

        //Raycast every frame
        RaycastToDetect();

        //Interact
        if (Input.GetKeyDown(KeyCode.E))
        {
            Interact();
        }

        //Crouch
        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            if (!isCrouching)
            {
                StartCoroutine(Crouch());
            }
        }

        //If we hold an object
        if(pickedObject != null)
        {
            //Picked object logic
            if (Input.GetKeyUp(KeyCode.E))
            {
                //Object is interactable
                pickedObject.isInteractable = true;

                //Get the rigidbody
                Rigidbody objectRb = pickedObject.GetComponent<Rigidbody>();

                //Make the rigidbody kinematic
                objectRb.isKinematic = false;

                //Unparent object
                objectRb.transform.parent = null;

                pickedObject = null;
            }

            if (Input.GetMouseButtonDown(0))
            {
                //Object is interactable
                pickedObject.isInteractable = true;

                //Get the rigidbody
                Rigidbody objectRb = pickedObject.GetComponent<Rigidbody>();

                //Make the rigidbody kinematic
                objectRb.isKinematic = false;

                //Unparent object
                objectRb.transform.parent = null;

                //Add force
                objectRb.AddForce(throwForce * cameraTransform.forward,ForceMode.Impulse);

                pickedObject = null;
            }
        }
 
    }
    public void OnDeathStuff()
    {
        cameraTransform.parent = null;
        cameraTransform.GetComponent<FirstPersonCamera>().enabled = false;
        Destroy(cameraTransform.transform.GetChild(1).gameObject);
        Destroy(cameraTransform.transform.GetChild(0).gameObject);

        Destroy(gameObject);
    }
    private void FixedUpdate()
    {
        //Movement logic
        Vector3 moveDirection = horizontalAxis * transform.right + verticalsAxis * transform.forward;
        Vector3 velocity = moveSpeed * moveDirection;
        velocity.y = rb.linearVelocity.y;

        rb.linearVelocity = velocity;
    }

    public void RaycastToDetect()
    {
        RaycastHit hit;
        //Raycast from the camera forward (middle of view)
        if (Physics.Raycast(cameraTransform.position, cameraTransform.forward, out hit, detectRange, interactableLayer))
        {
            //Get interactable script
            Interactable interactableScript = hit.collider.GetComponent<Interactable>();

            //If object is interactable
            if (interactableScript.isInteractable)
            {
                //Update the text (if necessary)
                if (interactionText.text != interactableScript.interactionName)
                    interactionText.text = interactableScript.interactionName;

                //Update the color of the middle circle (if necessary)
                if (middleCircle.color != circleColors[1])
                    middleCircle.color = circleColors[1];

                //Enable the UI (if necessary)
                if (!eIcon.activeSelf)
                    eIcon.SetActive(true);

            }
            //If the object is NOT interactable
            else
            {
                //Disable the UI if necessary
                if (eIcon.activeSelf)
                    eIcon.SetActive(false);
            }
          
        }
        //If there isn't an object
        else
        {
            //Update the circle color
            if (middleCircle.color != circleColors[0])
                middleCircle.color = circleColors[0];

            //Disable UI
            if (eIcon.activeSelf)
                eIcon.SetActive(false);
        }
    }

    public void Interact()
    {
        RaycastHit hit;
        //Raycast from the camera forward (middle of view)
        if (Physics.Raycast(cameraTransform.position, cameraTransform.forward, out hit, detectRange, interactableLayer))
        {
            //Get interactable script
            Interactable interactableScript = hit.collider.GetComponent<Interactable>();

            //If it is interactable, interact
            if(interactableScript.isInteractable)
            {
                //If object is not pickable
                if(!interactableScript.isPickable)
                    interactableScript.isActive = true;
                //If object is pickable
                else
                {
                    pickedObject = interactableScript;
                    //Object is not interactable
                    interactableScript.isInteractable = false;
                    //Get the rigidbody
                    Rigidbody objectRb = interactableScript.GetComponent<Rigidbody>();
                    //Make the rigidbody kinematic
                    objectRb.isKinematic = true;
                    //Stop movement
                    objectRb.linearVelocity = Vector3.zero;
                    //The parent of the object becomes the holder
                    objectRb.transform.parent = objectHolder;
                    //Place the object exactly at the holder position
                    objectRb.transform.localPosition = Vector3.zero;

                }
            }

        }
    }

    IEnumerator Crouch()
    {
        isCrouching = true;

        Vector3 startPosition = cameraTop;
        Vector3 endPosition = cameraBottom;

        if (isCrouched)
        {
            startPosition = cameraBottom;
            endPosition = cameraTop;

        }

        isCrouched = !isCrouched;

        for (float t = 0.0f; t < 1.0f; t += Time.deltaTime / crouchDuration)
        {
            cameraTransform.localPosition = Vector3.Lerp(startPosition, endPosition, t);
            yield return null;
        }

        cameraTransform.localPosition = endPosition;
        isCrouching = false;
    }
}

