using UnityEngine;

public class NPCInteractable : MonoBehaviour
{
    public GameObject tutorialPanel;
    public PlayerMovement playerMovementScript;
    private bool interacting=false;
    private void Start()
    {
        tutorialPanel.SetActive(false);
    }
    public void Interact()
    {
        if (tutorialPanel.TryGetComponent(out Tutorial tutorial)) { 
            if (!interacting)
            {
                interacting = true;
                tutorialPanel.SetActive(true);
                playerMovementScript.enabled = false;
                tutorial.DisplayMovementTutorial();
            }
            else
            {
                interacting = false;
                tutorialPanel.SetActive(false);
                playerMovementScript.enabled = true;
            }
        }
    }
}
