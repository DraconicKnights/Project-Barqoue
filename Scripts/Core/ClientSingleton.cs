using UnityEngine;

public class ClientSingleton<T> : MonoBehaviour where T : Component
{
    private static T Instance;

    public static T Singleton => Instance;

    protected virtual void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this as T;
        }
        
        DontDestroyOnLoad(gameObject);
    }
}
