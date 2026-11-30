using UnityEngine;
using UnityEngine.Events;

public class OnStartEventCall : MonoBehaviour
{
    public UnityEvent EventCall;
    bool run_once;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        if(run_once) return;
        run_once = true;
        //Debug.Log($"Calling OnStartEventCall on {gameObject.name}",gameObject);
        EventCall?.Invoke();
    }

}
