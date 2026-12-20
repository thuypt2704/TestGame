using UnityEngine;
using TMPro;

public class InteractionController : MonoBehaviour
{
    public NotePopupUI popupUI;
    [Header("Raycast Settings")]
    public Camera playerCamera;
    public float interactionDistance = 3f;

    [Header("UI")]
    public TMP_Text promptText;

    private IInteractable currentTarget;

    void Update()
    {
        if (popupUI != null && popupUI.IsOpen)
        {
            currentTarget = null;
            promptText.text = "";
            return;
        }

        CheckObject();

        if (currentTarget != null &&
            Input.GetKeyDown(KeyCode.E))
        {
            currentTarget.Interact();
        }
    }

    void CheckObject()
    {
        currentTarget = null;
        promptText.text = "";

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        RaycastHit hit;

        if (Physics.Raycast(
            ray,
            out hit,
            interactionDistance))
        {
            IInteractable target =
                hit.collider.GetComponentInParent<IInteractable>();

            if (target != null)
            {
                currentTarget = target;

                promptText.text =
                    target.GetPrompt();
            }
        }
    }
}
