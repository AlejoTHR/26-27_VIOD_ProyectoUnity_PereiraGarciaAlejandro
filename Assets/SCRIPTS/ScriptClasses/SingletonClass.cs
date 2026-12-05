using UnityEngine;

public class SingletonClass : MonoBehaviour
{
    public static SingletonClass Instance { get; private set; }
    private void Awake()
    {
        // SINGLETON SETTING
        if (Instance != null && Instance != this){
            Destroy(this);
        }
        else Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
