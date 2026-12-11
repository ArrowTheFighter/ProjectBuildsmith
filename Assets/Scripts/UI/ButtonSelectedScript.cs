using UnityEngine;
using UnityEngine.Events;

public class ButtonSelectedScript : MonoBehaviour
{
    bool thisButtonIsSelected;
    [SerializeField] UnityEvent OnButtonSelected;
    [SerializeField] UnityEvent OnButtonDeselected;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        SelectionWatcher.OnSelectionChanged += CheckIfThisButtonChanged;
    }

    void OnDisable()
    {
        SelectionWatcher.OnSelectionChanged -= CheckIfThisButtonChanged;
    }

    void CheckIfThisButtonChanged(GameObject newSelectedButton)
    {
        if(newSelectedButton == gameObject && !thisButtonIsSelected)
        {
            thisButtonIsSelected = true;
            OnButtonSelected?.Invoke();
            return;
        }

        if(thisButtonIsSelected && newSelectedButton != gameObject)
        {
            thisButtonIsSelected = false;
            OnButtonDeselected?.Invoke();
        }
    }
}
