using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Rewired;

public class TemerScrollPack : MonoBehaviour, Special {
    private string specialButton = string.Empty;
    string currentEffect;
    public float effectDuration;
    float effectStrength;
    public int effectDamage;
    public int cost = 0;
    public float cooldown = 0;
    public bool cDActive = false;
    Vector3 playerV;
    Vector3 playerV_2;
    Vector3 direction;
    Vector3 parentPosition;
    CharacterController playerController;
    public LayerMask layer;
    public GameObject currentHit;
    public PlayerStats stats;
    public Animator anim;
    public GameObject[] effects;
    public GameObject scroll;
    public GameObject scrollCopy;
    public GameObject temerObj; 
    public GameObject instaPoint;
    public bool isEnabled = false;
    [SerializeField] int usedScroll;
    [SerializeField] int scrollNumber;

    public int playerID;
    public GameObject pidArray;
    public Player rePlayer;
    public PlayerIdArrays ids;


    public void Activate()
    {
        Debug.Log("Activate has happened");
        parentPosition = instaPoint.transform.position;

        switch (scrollNumber, usedScroll==scrollNumber)
        {
            case (1, false):
                temerObj = Instantiate(effects[0], parentPosition, instaPoint.transform.rotation);
                break;

            case (2, false):
                temerObj = Instantiate(effects[1], parentPosition, instaPoint.transform.rotation);
                break;

            case (3, false):
                temerObj = Instantiate(effects[2], parentPosition, instaPoint.transform.rotation);
                break;

            case (4, false):
                temerObj = Instantiate(effects[3], parentPosition, instaPoint.transform.rotation);
                break;

            case (5, false):
                temerObj = Instantiate(effects[4], parentPosition, instaPoint.transform.rotation);
                break;

            case (6, false):
                temerObj = Instantiate(effects[5], parentPosition, instaPoint.transform.rotation);
                break;
            default:
                break;

        }
        usedScroll = scrollNumber;
        scrollCopy = Instantiate(scroll, parentPosition, instaPoint.transform.rotation);
        cDActive = true;
        anim.SetBool("Special 3", false);
        StartCoroutine(Ongoing(cooldown));
        Invoke("DestroyScroll", 3f);

    }

    public void Cancel()
    {

    }

    public IEnumerator Ongoing(float cooldown)
    {
        yield return new WaitForSeconds(cooldown);
        cDActive = false;
        Debug.Log("Cooldown is" + " " + cDActive);
        StopCoroutine(Ongoing(cooldown));
    }
    
    public void DestroyScroll()
    {
        Destroy(scrollCopy);
    }

    void Start()
    {
        playerController = gameObject.GetComponent<CharacterController>();
        anim = GetComponent<Animator>();
        scrollNumber = 1;
        usedScroll = 0;
        //effects = new GameObject[6];
        if (gameObject.GetComponent<PlayerMov>())
        {
            specialButton = "SpecialP1";
        }

        else if (gameObject.GetComponent<PlayerMovP2>())
        {
            specialButton = "SpecialP2";
        }

        //effects = new GameObject[6];


    }

    void Update()
    {
        playerV = transform.position + playerController.center;
        playerV_2 = transform.position;
        direction = transform.forward;
        stats = gameObject.GetComponent<PlayerStats>();

        pidArray = GameObject.Find("PlayerIdArray");
        ids = pidArray.GetComponent<PlayerIdArrays>();
        playerID = ids.playerIDs[0];
        rePlayer = ReInput.players.GetPlayer(playerID);

        if (rePlayer.GetButtonDown("UIVertical") && scrollNumber > 1)
        {
            scrollNumber--;

        }

        else if (rePlayer.GetNegativeButtonDown("UIVertical") && scrollNumber < 6)
        {
            scrollNumber++;
        }

        if (rePlayer.GetButtonDown("Special") && stats.CurrentMana >= cost && cDActive == false && isEnabled == true)
        {
            //anim.SetBool("Special 3", true);
            Activate();

        }

        else
        {

        }
    }

}
