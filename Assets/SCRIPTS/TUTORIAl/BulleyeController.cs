using UnityEngine;

public class BulleyeController : MonoBehaviour
{

    public static BulleyeController Instance;
    public GameObject[] Bulleye;

    private void Awake()
    {
        Instance = this;
    }

    public void SpawnBulleyes()
    {
        for (int i = 0; i < Bulleye.Length; i++)
        {
            Bulleye[i].gameObject.SetActive(true);
        }
    }

    private void Start()
    {
        Bulleye = new GameObject[transform.childCount];

        for (int i = 0; i < Bulleye.Length; i++)
        {
            Bulleye[i] = transform.GetChild(i).gameObject;
        }
        for (int i = 0; i < Bulleye.Length; i++)
        {
            Bulleye[i].gameObject.SetActive(false);
            Manager_Game.Instance.enemyCount++;
        }
    }


}
