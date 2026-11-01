using GameFlow;
using HutongGames.PlayMaker.Actions;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Rewired;

public class camConV2 : MonoBehaviour
{
    public Vector3 mouse;
    Vector3 smoothingv;
    public Vector3 mousePos;
    [SerializeField] private Quaternion cameraRotation; 
    public float sensitivity = 100f;
    public float smoothing = 5f;
    [SerializeField] private float distance;
    [SerializeField] private float minDistance = 2.0f;
    [SerializeField] private float maxDistance = 15.0f;

    [SerializeField] private float yMinLimit = -20f;
    [SerializeField] private float yMaxLimit = 80f;
    public int currentPosition; 
    public GameObject viewCone;
    public GameObject closestEnemy;
    Vector3 cameraPosition;
    [SerializeField] private Vector3 angles; 
    public List<GameObject> eneInView;
    public PlyrViewPort view;
    CharacterController playerController;
    private Vector3 targetPosition;
    private Vector3 velocity = Vector3.zero;

    public bool lockingOn; 

    [SerializeField] private GameObject playerObj;
    

    public int playerID;
    public GameObject pidArray;
    public Player rePlayer;
    public PlayerIdArrays ids;


    // Use this for initialization
    void Start()
    {
        pidArray = GameObject.Find("PlayerIdArray");
        ids = pidArray.GetComponent<PlayerIdArrays>();
        playerID = ids.playerIDs[0];
        rePlayer = ReInput.players.GetPlayer(playerID);

        //player = transform.parent.gameObject;
        playerObj = this.gameObject;
        lockingOn = false;
        playerController = playerObj.GetComponent<CharacterController>();
        angles = transform.eulerAngles; 
        
    }



    // Update is called once per frame
    void Update()
    {
        cameraPosition = playerObj.transform.position;
        view = viewCone.GetComponent<PlyrViewPort>();
        eneInView = view.coll;
        /*mousePos = new Vector2(Input.GetAxisRaw(playerCamX), Input.GetAxisRaw(playerCamY));
        mousePos = Vector2.Scale(mousePos, new Vector2(sensitivity * smoothing, sensitivity * smoothing));
        smoothingv.x = Mathf.Lerp(smoothingv.x, mousePos.x, 1f / smoothing);
        smoothingv.y = Mathf.Lerp(smoothingv.y, mousePos.y, 1f / smoothing);
        mouse += smoothingv * Time.deltaTime;*/

        //playerRotation = playerController.transform.rotation;

        //mouse.y = Mathf.Clamp(mouse.y, 0, 0);

        if (rePlayer.GetButtonDown("LockOn") && !lockingOn)
        {
            LockOnStart();
        }

        else if(rePlayer.GetButtonDown("LockOn") && lockingOn)
        {
            freeCamera();

        }

       if (!lockingOn)
        {
            //transform.rotation = Quaternion.AngleAxis(-mouse.y, Vector3.right);

            mousePos = new Vector3(rePlayer.GetAxisRaw("LookHorizontal"), rePlayer.GetAxisRaw("LookVertical"));
            mousePos = Vector3.Scale(mousePos, new Vector3(sensitivity * smoothing, sensitivity * smoothing));
            smoothingv.x = Mathf.Lerp(smoothingv.x, mousePos.x, 1f / smoothing);
            smoothingv.y = Mathf.Lerp(smoothingv.y, mousePos.y, 1f / smoothing);
            mouse += smoothingv * Time.deltaTime;

            //playerController.transform.rotation = Quaternion.AngleAxis(mouse.x, player.transform.up);
            //cameraRotation = Quaternion.Euler(mouse);
            playerObj.transform.rotation = Quaternion.AngleAxis(mouse.x, playerObj.transform.up);
            
        }

        else if(lockingOn)
        {
            LockingOn(closestEnemy);
        }


    }

    private void LateUpdate()
    {
         

    }


    public void LockOnStart()
    {
        float distanceToClosestEnemy = Mathf.Infinity;
        
        for (int i = 0; i < eneInView.Count; i++)
        {
            //distance = Vector3.Distance(eneInView[i].transform.position, playerPosition);
            distance = (eneInView[i].transform.position - cameraPosition).sqrMagnitude;

            if (distance < distanceToClosestEnemy)
            {
                distanceToClosestEnemy = distance;
                closestEnemy = eneInView[i];
                currentPosition = i;
            }
        }

        lockingOn = true; 
    }

    public void LockingOn(GameObject enemy)
    {

        //playerController.transform.LookAt(enemy.transform);

        try
        {
            playerController.transform.LookAt(enemy.transform);
        }

        catch (Exception e)
        {
            LockOnStart();
        }

        if (rePlayer.GetButtonDown("SwitchLeft"))
        {
            if(currentPosition != 0)
            {
                enemy = eneInView[currentPosition - 1];
                currentPosition = eneInView.IndexOf(enemy);
                closestEnemy = enemy;
                playerController.transform.LookAt(enemy.transform);
            }
        }

        else if(rePlayer.GetButtonDown("SwitchRight"))
        {
            if (currentPosition != (eneInView.Count - 1))
            {
                enemy = eneInView[currentPosition + 1];
                currentPosition = eneInView.IndexOf(enemy);
                closestEnemy = enemy;
                playerController.transform.LookAt(enemy.transform);
            }
        }

        if(eneInView.Count == 0)
        {
            freeCamera();
        }

        
    }

    public void freeCamera()
    {
        mouse = Vector2.zero;
        lockingOn = false;
        //playerController.transform.rotation = playerRotation;
        
    }

    
}
