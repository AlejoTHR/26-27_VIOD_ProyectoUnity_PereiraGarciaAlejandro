using System.Collections.Generic;
using UnityEngine;

public class TestTarget : MonoBehaviour
{

    HealthSystem parent_healthSys;
    Collider parent_collider;
    public Transform[] _Pieces;
    public List<Vector3> _PiecesOriginalPosition;
    public List<Quaternion> _PiecesOriginalRotation;
    public GameObject TargetFace;

    public GameObject AddDiceBlank;
    public GameObject AddDiceFire;
    public float restoreTimer;
    public float restoreVelocityIndex;

    public int DropChance;
    public bool alive;



    private void Start()
    {
      

        parent_healthSys = GetComponentInParent<HealthSystem>();
        parent_collider = GetComponentInParent<BoxCollider>();

        // SET PIECES
        _Pieces = new Transform[gameObject.transform.childCount];

        // GET PIECES
        for (int i = 0; i < _Pieces.Length; i++)
        {
            _Pieces[i] = gameObject.transform.GetChild(i);
        }

        // GET ORIGNAL POSITION AN SET GRAVITY TO FALSE
        foreach (Transform child in _Pieces)
        {
            _PiecesOriginalPosition.Add(child.transform.position);
            _PiecesOriginalRotation.Add(child.transform.rotation);

            child.gameObject.GetComponent<Rigidbody>().useGravity = false;
            child.gameObject.GetComponent<Collider>().enabled = false;
        }


    }

    public void AddDiceAmount() 
    {
        if (Manager_Game.Instance != null)
        {
            int randChance = Random.Range(0, DropChance+1);
            if (randChance >= (int)(DropChance * 0.75f))
            {
                Manager_Game.Instance._playerDices.dicePouch.Add(AddDiceFire);
                Manager_Game.Instance._playerDices.CountDice();
            }
            else
            {
                Manager_Game.Instance._playerDices.dicePouch.Add(AddDiceBlank);
                Manager_Game.Instance._playerDices.CountDice();

            }
        }
    }
    public void DestroyTarget()
    {
        // WHEN DESTROYED
        if (parent_healthSys.HealthCurrent <= 0)
        {
            AddDiceAmount();

            // UN SET OTHERS
            TargetFace.gameObject.SetActive(false);
            parent_collider.enabled = false;

            // SET THIS
            gameObject.SetActive(true);

            for (int i = 0; i < _Pieces.Length; i++)
            {
                _Pieces[i].gameObject.GetComponent<Rigidbody>().useGravity = true;

                _Pieces[i].gameObject.GetComponent<Collider>().enabled = true;

                _Pieces[i].gameObject.GetComponent<Rigidbody>().AddForce(new Vector3(Random.Range(-0.1f, 0.1f), Random.Range(-0.1f, 0.1f), Random.Range(-0.1f, 0.1f))); ;
            }
            alive = true;


            Manager_Game.Instance.enemyCount--;
            
            
            Destroy(parent_collider.gameObject, 10f);
        }
    }

    /*
    IEnumerator Restoring()
    {
        yield return new WaitForSeconds(restoreTimer);

        for (int i = 0; i < _Pieces.Length; i++)
        {
            // DEATIVATE AGAIN
            _Pieces[i].gameObject.GetComponent<Rigidbody>().useGravity = false;
            _Pieces[i].gameObject.GetComponent<Collider>().enabled = false;

            // MOVE TO ORIGINAL POSITION
            _Pieces[i].transform.position = Vector3.Lerp(_Pieces[i].transform.position, _PiecesOriginalPosition[i], restoreVelocityIndex);
            _Pieces[i].transform.rotation = Quaternion.Lerp(_Pieces[i].transform.rotation, _PiecesOriginalRotation[i], restoreVelocityIndex);
        }

        yield return new WaitForSeconds(1f);

        for (int i = 0; i < _Pieces.Length; i++)
        {
            // MOVE TO ORIGINAL POSITION
            _Pieces[i].transform.position = _PiecesOriginalPosition[i];
            _Pieces[i].transform.rotation = _PiecesOriginalRotation[i];
        }

        TargetFace.gameObject.SetActive(true);

        gameObject.SetActive(false);

        parent_collider.enabled = true;

        parent_healthSys.HealthCurrent = parent_healthSys.HealthMax;

    }
    */

    private void Update()
    {
        if (!alive)
        {
            DestroyTarget();
        }
    }



}
