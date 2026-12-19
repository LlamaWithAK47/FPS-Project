using UnityEngine;

public class BossArea : MonoBehaviour
{
    public Wizard wizardScript;

    private void OnTriggerEnter(Collider other)
    {
        if (wizardScript != null)
        {
            if (other.CompareTag("Player"))
            {
                wizardScript.StartBehaviour();
            }
        }

    }


    private void OnTriggerExit(Collider other)
    {
        if (wizardScript != null)
        {
            if (other.CompareTag("Player"))
            {
                wizardScript.StopBehaviour();
            }
        }
    }

}
