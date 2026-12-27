using JetBrains.Annotations;
using Rewired;
using System.Collections;
using UnityEngine;
[DefaultExecutionOrder(-150)]
public class PlayerReferences : MonoBehaviour
{
    public playerAnim pAnim;
    public Animator anim;
    public PlayerStats stats;
    public CharacterController controller;
    public PlayerCombat combat;
    public PlayerMov movement;
    public StatusStates status;
    public PlayerAttack attack;
    public PlayerRangedAttack rangedAttack;
    public int playerSlot;
    public GameObject viewCone;
    public int playerID;
    public GameObject pidArray;
    public Player rePlayer;
    public PlayerIdArrays ids;
    public float attackNumber;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        pAnim = GetComponent<playerAnim>();
        anim = GetComponent<Animator>();
        stats = GetComponent<PlayerStats>();
        controller = GetComponent<CharacterController>();
        combat = GetComponent<PlayerCombat>();
        movement = GetComponent<PlayerMov>();
        status = GetComponent<StatusStates>();
        attack = GetComponentInChildren<PlayerAttack>();
        rangedAttack = GetComponent<PlayerRangedAttack>();
        attackNumber = stats.playerAttackNumberTotal;
        pidArray = GameObject.Find("PlayerIdArray");
        ids = pidArray.GetComponent<PlayerIdArrays>();
        Debug.Log("Player IDs is " + ids.playerIDs);
        playerID = ids.playerIDs[playerSlot];
        rePlayer = ReInput.players.GetPlayer(playerID);
        Debug.Log(rePlayer.descriptiveName);

    }
    void Start()
    {
        /*pidArray = GameObject.Find("PlayerIdArray");
        ids = pidArray.GetComponent<PlayerIdArrays>();
        Debug.Log("Player IDs is " + ids.playerIDs);
        playerID = ids.playerIDs[playerSlot];
        rePlayer = ReInput.players.GetPlayer(playerID);
        Debug.Log(rePlayer.descriptiveName);*/
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
