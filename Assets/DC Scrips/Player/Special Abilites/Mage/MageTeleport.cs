using GameFlow;
using Rewired;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

public class MageTeleport : MonoBehaviour, Special
{
    public float cost = 0;
    public float cooldown = 0;
    public bool cDActive = false;
    //CharacterController playerController;
    public LayerMask layer;
    public PlayerStats stats;
    public Animator anim;
    public List<GameObject> teleportPoints;
    public List<GameObject> teleportPlayerList;
    public List<GameObject> teleportTargets;
    public List<GameObject> fullTeleportList;
    public GameObject teleportNode;
    public GameObject newNode;
    public GameObject oldNode;
    public GameObject instaPoint;
    public Vector3 playerPos; 
    [SerializeField] int teleportSlotNumber;
    [SerializeField] int teleportSlotMax;
    [SerializeField] float sphereRadius;
    [SerializeField] float teleportSpacing;
    [SerializeField] Vector3 teleportOffsetFwd;
    [SerializeField] Vector3 teleportOffsetLeft;
    [SerializeField] Vector3 teleportOffsetRight;
    [SerializeField] Vector3 teleportOffsetBack;
    public bool isEnabled = false;
    public Player rePlayer;
    public PlayerReferences playerRefs;
    public WorldHandler worldRefs;

    public void Activate()
    {
        Debug.Log("Long Press Worked");
        Collider[] targets = Physics.OverlapSphere(playerPos, sphereRadius, layer, QueryTriggerInteraction.UseGlobal);
        foreach (var players in targets)
        {
            teleportPlayerList.Add(players.gameObject);
        }

        int indexLoop = 0;
        foreach (var player in teleportPlayerList)
        {
            switch (teleportSlotNumber, indexLoop)
            {
                case (1, 0):
                    player.gameObject.transform.position = fullTeleportList[0].transform.position + teleportOffsetBack;
                    break;
                case (1, 1):
                    player.gameObject.transform.position = fullTeleportList[0].transform.position + teleportOffsetLeft;
                    break;
                case (1, 2):
                    player.gameObject.transform.position = fullTeleportList[0].transform.position + teleportOffsetRight;
                    break;
                case (1, 3):
                    player.gameObject.transform.position = fullTeleportList[0].transform.position + teleportOffsetFwd;
                    break;
                case (2, 0):
                    player.gameObject.transform.position = fullTeleportList[1].transform.position + teleportOffsetBack;
                    break;
                case (2, 1):
                    player.gameObject.transform.position = fullTeleportList[1].transform.position + teleportOffsetLeft;
                    break;
                case (2, 2):
                    player.gameObject.transform.position = fullTeleportList[1].transform.position + teleportOffsetRight;
                    break;
                case (2, 3):
                    player.gameObject.transform.position = fullTeleportList[1].transform.position + teleportOffsetFwd;
                    break;
                case (3, 0):
                    player.gameObject.transform.position = fullTeleportList[2].transform.position + teleportOffsetBack;
                    break;
                case (3, 1):
                    player.gameObject.transform.position = fullTeleportList[2].transform.position + teleportOffsetLeft;
                    break;
                case (3, 2):
                    player.gameObject.transform.position = fullTeleportList[2].transform.position + teleportOffsetRight;
                    break;
                case (3, 3):
                    player.gameObject.transform.position = fullTeleportList[2].transform.position + teleportOffsetFwd;
                    break;
                case (4, 0):
                    player.gameObject.transform.position = fullTeleportList[3].transform.position + teleportOffsetBack;
                    break;
                case (4, 1):
                    player.gameObject.transform.position = fullTeleportList[3].transform.position + teleportOffsetLeft;
                    break;
                case (4, 2):
                    player.gameObject.transform.position = fullTeleportList[3].transform.position + teleportOffsetRight;
                    break;
                case (4, 3):
                    player.gameObject.transform.position = fullTeleportList[3].transform.position + teleportOffsetFwd;
                    break;
                case (5, 0):
                    player.gameObject.transform.position = fullTeleportList[4].transform.position + teleportOffsetBack;
                    break;
                case (5, 1):
                    player.gameObject.transform.position = fullTeleportList[4].transform.position + teleportOffsetLeft;
                    break;
                case (5, 2):
                    player.gameObject.transform.position = fullTeleportList[4].transform.position + teleportOffsetRight;
                    break;
                case (5, 3):
                    player.gameObject.transform.position = fullTeleportList[4].transform.position + teleportOffsetFwd;
                    break;
                case (6, 0):
                    player.gameObject.transform.position = fullTeleportList[5].transform.position + teleportOffsetBack;
                    break;
                case (6, 1):
                    player.gameObject.transform.position = fullTeleportList[5].transform.position + teleportOffsetLeft;
                    break;
                case (6, 2):
                    player.gameObject.transform.position = fullTeleportList[5].transform.position + teleportOffsetRight;
                    break;
                case (6, 3):
                    player.gameObject.transform.position = fullTeleportList[5].transform.position + teleportOffsetFwd;
                    break;
                default:
                    break;
            }
            indexLoop++;
        }

        if(teleportPlayerList.Count > 1)
        {
            teleportPlayerList.RemoveRange(1, teleportPlayerList.Count - 1);
        }
        cDActive = true;
        anim.SetBool("Special 4", false);
        StartCoroutine(Ongoing(cooldown));
    }

    public void Cancel()
    {
        throw new System.NotImplementedException();
    }

    public IEnumerator Ongoing(float cooldown)
    {
        yield return new WaitForSeconds(cooldown);
        cDActive = false;
        Debug.Log("Cooldown is" + " " + cDActive);
        StopCoroutine(Ongoing(cooldown));
    }

    void PlaceTeleportPoint()
    {
        if (teleportPoints.Count < 2)

        {
            newNode = Instantiate(teleportNode, instaPoint.transform.position, instaPoint.transform.rotation);
            newNode.GetComponent<MageTelPoint>().teleport = this;
            teleportPoints.Add(newNode);
            fullTeleportList.Add(newNode);
        }

        else
        {
            oldNode = teleportPoints[0];
            teleportPoints.RemoveAt(0);
            oldNode.GetComponent<MageTelPoint>().RemovePoint();
            newNode = Instantiate(teleportNode, instaPoint.transform.position, instaPoint.transform.rotation);
            newNode.GetComponent<MageTelPoint>().teleport = this;
            teleportPoints.Add(newNode);
            fullTeleportList.Add(newNode);

        }


    }

    void CreateTeleportList()
    {
        teleportPlayerList = new List<GameObject>();
        foreach (var player in worldRefs.players)
        {
            teleportTargets.Add(player);
        }

        teleportPoints = new List<GameObject>(GameObject.FindGameObjectsWithTag("TeleportNode"));
        foreach (var player in teleportTargets)
        {
            fullTeleportList.Add(player);
        }

        foreach (var point in teleportPoints)
        {
            fullTeleportList.Add(point);
        }

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerRefs = GetComponent<PlayerReferences>();
        //playerController = playerRefs.controller;
        anim = playerRefs.anim;
        stats = playerRefs.stats;

        rePlayer = playerRefs.rePlayer;
        teleportSlotNumber = 1;
        playerPos = gameObject.transform.position;
        teleportOffsetFwd = Vector3.forward * teleportSpacing;
        teleportOffsetLeft = Vector3.right * -teleportSpacing;
        teleportOffsetRight = Vector3.right * teleportSpacing;
        teleportOffsetBack = Vector3.forward * -teleportSpacing;

        teleportPoints = new List<GameObject>();
        teleportPlayerList = new List<GameObject>();
        teleportTargets = new List<GameObject>();
        fullTeleportList = new List<GameObject>();
        foreach (var player in worldRefs.players)
        {
            teleportTargets.Add(player);
        }
        fullTeleportList = teleportTargets;
        teleportPlayerList.Add(this.gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        teleportSlotMax = fullTeleportList.Count;
        if(teleportSlotNumber > teleportSlotMax)
        {
            teleportSlotNumber = teleportSlotMax;
        }
        
        if (rePlayer.GetButtonDown("UIVertical") && teleportSlotNumber > 1)
        {
            teleportSlotNumber--;

        }

        else if (rePlayer.GetNegativeButtonDown("UIVertical") && teleportSlotNumber < teleportSlotMax)
        {
            teleportSlotNumber++;
        }
        
        if (rePlayer.GetButtonLongPressDown("Special") && stats.CurrentMana >= cost && cDActive == false && isEnabled == true)
        {
            anim.SetBool("Special 4", true);
            //Activate();

        }

        if (rePlayer.GetButtonDown("Special") && stats.CurrentMana >= cost && cDActive == false && isEnabled == true)
        {
            //anim.SetBool("Special 3", true);
            PlaceTeleportPoint();

        }
    }

}
