using UnityEngine;
using UnityEngine.Events;

public class ActivateAfterXAmountOfTimes : MonoBehaviour
{
    public int RequiredAmount;
    int currentAmount;

    public UnityEvent Activate;
    bool activated;

    public bool DebugThisScript;

    public void InscreaseAmount()
    {
        currentAmount++;
        if(DebugThisScript)
        {
            Debug.Log($"New amount is {currentAmount}", gameObject);
        }
        if (currentAmount >= RequiredAmount && !activated)
        {
            Activate?.Invoke();
            activated = true;
        }
    }

    public void DecreaseAmount()
    {
        currentAmount--;
     }
}
