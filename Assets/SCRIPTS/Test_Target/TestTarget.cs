using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestTarget : MonoBehaviour
{
    public GameObject _PopUpDmg;

    HealthSystem healthSys;
    Collider cllidr;
    public Transform[] _Pieces;
    public List<Vector3> _PiecesOriginalPosition;
    public List<Quaternion> _PiecesOriginalRotation;

    public float restoreTimer;
    public float restoreTimerMax;
    public float restoreVelocity;
    public bool destroyed = false;

    private void Start()
    {
        restoreTimer = restoreTimerMax;
        healthSys = GetComponent<HealthSystem>();
        cllidr = GetComponent<BoxCollider>();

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
    public void DestroyTarget()
    {
        cllidr.enabled = false;

        for (int i = 0; i < _Pieces.Length; i++)
        {
            _Pieces[i].gameObject.GetComponent<Rigidbody>().useGravity = true;
            _Pieces[i].gameObject.GetComponent<Collider>().enabled = true;
            _Pieces[i].gameObject.GetComponent<Rigidbody>().AddForce(new Vector3(Random.Range(-0.1f,0.1f), Random.Range(-0.1f, 0.1f), Random.Range(-0.1f, 0.1f))); ;
        }

    }

    IEnumerator Restoring()
    {
        yield return new WaitForSeconds(restoreTimerMax);

        Debug.Log("RESTORING");
        for (int i = 0; i < _Pieces.Length; i++)
        {

            _Pieces[i].transform.position = Vector3.Lerp(_Pieces[i].transform.position, _PiecesOriginalPosition[i], restoreVelocity);
            _Pieces[i].transform.rotation = Quaternion.Lerp(_Pieces[i].transform.rotation, _PiecesOriginalRotation[i], restoreVelocity);


            _Pieces[i].gameObject.GetComponent<Rigidbody>().useGravity = false;
            _Pieces[i].gameObject.GetComponent<Collider>().enabled = false;
        }
        yield return new WaitForSeconds(restoreTimerMax);
        cllidr.enabled = true;
        healthSys.HealthCurrent = healthSys.HealthMax;
        restoreTimer = restoreTimerMax;

        destroyed = false;
        Debug.Log("RESTOREDD");
    }

    public void ShowPopUpDmg()
    {
        Instantiate(_PopUpDmg, transform.position, Quaternion.identity, transform);
    }

    private void Update()
    {   
        // WHEN DESTROYED
        if(healthSys.HealthCurrent <= 0 && !destroyed)
        {
            DestroyTarget();

            destroyed = true;
        }

        if (destroyed)
        {
            StartCoroutine(Restoring());
        }

        ShowPopUpDmg();



    }



}
