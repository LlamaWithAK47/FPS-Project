using UnityEngine;

public class Interactable : MonoBehaviour
{
    public bool isActive;
    public string interactionName;
    public bool isInteractable;
    public bool isPickable;

    private void Start()
    {
        if (isPickable)
        {
            interactionName = "Pick " + gameObject.name;
        }
    }
}
