using UnityEngine;
using UnityEngine.EventSystems;

public class MenuSelectionManager : MonoBehaviour
{
    [SerializeField] private GameObject firstSelectedButton;

    // Runs automatically whenever this UI panel is enabled
    private void OnEnable()
    {
        SetInitialSelection();
    }

    public void SetInitialSelection()
    {
        if (EventSystem.current == null || firstSelectedButton == null) return;

        EventSystem.current.SetSelectedGameObject(null);

        EventSystem.current.SetSelectedGameObject(firstSelectedButton);
    }
}
