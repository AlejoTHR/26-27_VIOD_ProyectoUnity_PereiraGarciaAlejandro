using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Tutorial : MonoBehaviour
{
    public static Tutorial Instance;
    private void Awake()
    {
        Instance = this;
    }


    public AudioSource audioSource;
    public AudioClip yehaw;
    public AudioClip ow;
    [Header("------Spawn Bulleyes------")]
    public BulleyeController _bulleye;
    public Image _Finish;
    public Image _HUD;
    public Image _Instructions;
    public TextMeshProUGUI _FinishText;
    public TextMeshProUGUI _TutorialTimer;

    [Header("------UI COMPONENTS------")]
    public TextMeshProUGUI move;
    public TextMeshProUGUI jump;
    public TextMeshProUGUI reload;
    public TextMeshProUGUI attack;
    public TextMeshProUGUI shoot;
    public TextMeshProUGUI dash;
    public TextMeshProUGUI collect;
    public TextMeshProUGUI AllSet;

    [Header("------BOOLEANS------")]
    public bool hasW;
    public bool hasA;
    public bool hasD;
    public bool hasS;
    public bool hasJump;
    public bool hasShoot;
    public bool hasDash;
    public bool hasReload;
    public bool hasAttack;
    public bool hasCollect;
    public bool allSet;
    public bool finishControls;

    public bool SetMove;
    public bool SetJump;
    public bool SetShoot;
    public bool SetAttack;
    public bool SetDash;
    public bool SetCollect;
    public bool SetReloads;


    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }
    public void SetText(TextMeshProUGUI text, string newText)
    {
        StartCoroutine(TextAnim(text, newText));
        text.color = Color.green;
    }

    IEnumerator TextAnim(TextMeshProUGUI text, string newText)
    {
        // ALPHA ANIM
        yield return new WaitForSeconds(0.1f);
        text.alpha -= 10;
        yield return new WaitForSeconds(0.1f);
        text.alpha -= 10; 
        yield return new WaitForSeconds(0.1f);
        text.alpha -= 10;
        yield return new WaitForSeconds(0.1f);
        text.alpha -= 10;

        text.text = newText;

        text.alpha += 10;
        yield return new WaitForSeconds(0.1f);
        text.alpha += 10;
        yield return new WaitForSeconds(0.1f);
        text.alpha += 10;
        yield return new WaitForSeconds(0.1f);
        text.alpha += 10;
    }


    public void CheckMove()
    {
        if (Manager_Input.Instance.input.Player.Move.ReadValue<Vector2>().x > 0) hasD = true;
        if (Manager_Input.Instance.input.Player.Move.ReadValue<Vector2>().x < 0) hasA = true;
        if (Manager_Input.Instance.input.Player.Move.ReadValue<Vector2>().y > 0) hasW = true;
        if (Manager_Input.Instance.input.Player.Move.ReadValue<Vector2>().y < 0) hasS = true;

        if (hasD && hasA && hasW && hasS)
        {
            SetText(move, "Move those boots!");
            SetMove = true;
        }
    }

    public void CheckCollect()
    {
        if (hasCollect)
        {
            SetText(collect, "My favorite one");
            SetCollect = true;
        }
    }

    public void Checkjump()
    {
        if (Manager_Input.Instance.input.Player.Jump.WasPressedThisFrame())
        {
            hasJump = true;
        }
        if (hasJump)
        {
            SetText(jump, "Afraid of heights?");
            SetJump = true;
        }
    }

    public void CheckAttack()
    {
        if (Manager_Input.Instance.input.Player.Attack.WasPressedThisFrame())
        {
            hasAttack = true;
        }
        if (hasAttack)
        {
            SetText(attack, "Ran out of bullets, not options!");
            SetAttack = true;
        }

    }
    public void CheckDash()
    {
        if (Manager_Input.Instance.input.Player.Dash.WasPressedThisFrame())
        {
            hasDash = true;
        }
        if (hasDash)
        {
            SetText(dash, "Hold your horses, too fast !");
            SetDash = true;
        }

    }

    public void CheckShoot()
    {
        if (Manager_Input.Instance.input.Player.Shoot.WasPressedThisFrame())
        {
            hasShoot = true;
        }
        if (hasShoot)
        {
            SetText(shoot, "Say hello to my lil' friend!");
            SetShoot = true;
        }
    }

    public void CheckReload()
    {
        if (Manager_Input.Instance.input.Player.Reload.WasPressedThisFrame())
        {
            hasReload = true;
        }
        if (hasReload)
        {
            SetText(reload, "Always prepared to gamble !");
            SetReloads = true;
        }
    }

    public void GoDestroyTargets()
    {
        move.gameObject.SetActive(false);
        jump.gameObject.SetActive(false);
        reload.gameObject.SetActive(false);
        attack.gameObject.SetActive(false);
        shoot.gameObject.SetActive(false);
        dash.gameObject.SetActive(false);
        collect.gameObject.SetActive(false);

        AllSet.gameObject.SetActive(true);
        AllSet.color = Color.red;
        AllSet.color = Color.white;
        finishControls = true;
    }

    private void Update()
    {
        _TutorialTimer.text = Manager_Game.Instance.timer.ToString();

        if (!SetMove) CheckMove();
        if (!SetJump) Checkjump();
        if (!SetAttack) CheckAttack();
        if (!SetReloads) CheckReload();
        if (!SetShoot) CheckShoot();
        if (!SetDash) CheckDash();
        if (!SetCollect) CheckCollect();


        if(SetMove && SetJump && SetAttack && SetReloads && SetShoot && SetDash && SetCollect && !allSet)
        {
            allSet = true;
        }
        if (allSet && !finishControls)
        {
            GoDestroyTargets();
            _bulleye.SpawnBulleyes();
            finishControls = true;
        }


        FINISH();
    }

    public void FINISH()
    {
        if (Manager_Game.Instance.timeOut)
        {
            Cursor.lockState = CursorLockMode.None;
            Time.timeScale = 0f;
            Manager_Input.Instance.SetInputToPause(false);

            _Finish.gameObject.SetActive(true);
            _FinishText.text = "Damn, thats too bad mijo...";

            audioSource.clip = ow;
            Debug.Log("PLAY");
            audioSource.Play();

        }
        if (Manager_Game.Instance.enemyCount == 0)
        {
            Cursor.lockState = CursorLockMode.None;
            Time.timeScale = 0f;
            Manager_Input.Instance.SetInputToPause(false);

            _HUD.gameObject.SetActive(false);
            _Instructions.gameObject.SetActive(false);

            _Finish.gameObject.SetActive(true);
            _FinishText.text = "Thats how you do it compadre !";

            audioSource.clip = yehaw;
            audioSource.Play();
        }
    }

}
