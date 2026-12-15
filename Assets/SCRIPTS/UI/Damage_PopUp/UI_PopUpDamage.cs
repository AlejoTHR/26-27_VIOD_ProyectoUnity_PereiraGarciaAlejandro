using UnityEngine;

public class UI_PopUpDamage : MonoBehaviour
{

    public float destroyTime;
    public Vector3 offset;
    public Vector3 RandomPosition;

    private void Start()
    {
        Destroy(gameObject, destroyTime);

        transform.localPosition += offset;

        transform.localPosition += new Vector3(
            Random.Range(-RandomPosition.x, RandomPosition.x),
            Random.Range(-RandomPosition.y, RandomPosition.y),
            Random.Range(-RandomPosition.z, RandomPosition.z)
            );
    }

}
 