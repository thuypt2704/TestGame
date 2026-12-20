
using UnityEngine;

public class NoteInteractable : MonoBehaviour, IInteractable
{
    [Header("Note Information")]
    public string noteTitle;

    [TextArea(5, 15)]
    public string noteContent;

    [Header("Popup")]
    public NotePopupUI popupUI;

    public string GetPrompt()
    {
        return "[E] Đọc ghi chú";
    }

    public void Interact()
    {
        popupUI.Open(
            noteTitle,
            noteContent
        );
    }
}
