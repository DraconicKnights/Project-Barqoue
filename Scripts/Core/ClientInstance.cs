using UnityEngine;

public class ClientInstance<T> : MonoBehaviour where T : Component
{
    private static T _Instance;

    public static T Instance => _Instance;
        
    protected virtual void Awake()
    {
        if (_Instance != null && _Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            _Instance = this as T;
        }
    }
}