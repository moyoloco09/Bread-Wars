using UnityEngine;
public class PlayerInteract : MonoBehaviour
{
    public float interactRadius = 2f;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            Collider[] colliders = Physics.OverlapSphere(transform.position, interactRadius);
            foreach (Collider collider in colliders)
            {
                if (collider.TryGetComponent(out NPCInteractable interactable))
                {
                    interactable.Interact();
                }
            }
        }
    }
}
