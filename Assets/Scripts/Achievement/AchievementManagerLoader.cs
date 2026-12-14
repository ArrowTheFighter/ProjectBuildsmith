using Steamworks;
using UnityEngine;


public class AchievementManagerLoader : MonoBehaviour
{
    [SerializeField] GameObject AchievementManagerPrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        GameObject AchievementManagerInstance = Instantiate(AchievementManagerPrefab);

        DontDestroyOnLoad(AchievementManagerInstance);

        DontDestroyOnLoad(gameObject);
    }

    void OnApplicationQuit()
    {
        SteamAPI.Shutdown();
    }
}
