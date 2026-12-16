using UnityEngine;

public class Door : MonoBehaviour
{
    private Interactable interactableScript;
    private Animator animator;

    private bool isOpen;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        interactableScript = GetComponent<Interactable>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (interactableScript.isInteractable)
        {
            if (interactableScript.isActive)
            {
                interactableScript.isActive = false;

                if (!isOpen)
                {
                    Open();
                }
                else
                {
                    Close();
                }
            }
        }
  
    }

    void Open()
    {
        isOpen = true;
        interactableScript.isInteractable = false;
        interactableScript.interactionName = gameObject.name + " Close";
        animator.Play("Door_Open");
    }

    void Close()
    {
        isOpen = false;
        interactableScript.isInteractable = false;
        interactableScript.interactionName = gameObject.name + " Open";
        animator.Play("Door_Close");
    }

    public void MakeInteractable()
    {
        interactableScript.isInteractable = true;
    }
}
