using UnityEngine;

public class Manager_Game : MonoBehaviour
{
    public static Manager_Game Instance { get; private set; }

    [Header("------PRINT PLAYER ATRIBUTES------")]
    public GameObject Player;
    public HealthSystem _playerHealth;
    public DiceKeep _playerDices;
    public PlayerShootController _playerShoot;

    [Header("------ENEMY COUNT------")]
    public float enemyCount;
    public float enemyCountMax;

    [Header("TIME")]
    public float timer;
    public float timerMax;
    public bool timeOut;


    private void Awake()
    {
        Instance = this;
        timer = timerMax;
    }


    private void Update()
    {
        if (!timeOut)
        {
            timer -= Time.deltaTime;
            if (timer <= 0)
            {
                timer = 0;
                timeOut = true;
            }
        }

    }







}
