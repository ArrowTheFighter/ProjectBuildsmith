using UnityEngine;

public class ToggleGameObject : MonoBehaviour
{
    [SerializeField] GameObject gameObjectToToggle;
   
    public void Toggle()
    {
        gameObjectToToggle.SetActive(!gameObjectToToggle.activeSelf);
    }
}
