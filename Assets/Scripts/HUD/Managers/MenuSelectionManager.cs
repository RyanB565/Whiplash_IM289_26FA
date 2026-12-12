using UnityEngine;
using UnityEngine.EventSystems;

public class MenuSelectionManager : MonoBehaviour
{
    [SerializeField] private GameObject firstSelectedButton;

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
