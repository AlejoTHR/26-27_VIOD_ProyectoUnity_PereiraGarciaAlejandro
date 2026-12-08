using UnityEngine;

public class Manager_Game : MonoBehaviour
{
    public static Manager_Game Instance { get; private set; }

    [Header("------PRINT PLAYER ATRIBUTES------")]
    public GameObject Player;
    public HealthSystem _playerHealth;
    public DiceKeep _playerDices;
    public PlayerShootController _playerShoot;

    private void Awake()
    {
        // SINGLETON SETTING
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else Instance = this;
        DontDestroyOnLoad(gameObject);
    }


}
