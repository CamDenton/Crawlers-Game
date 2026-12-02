using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Rewired;

public class CamConAltV2 : MonoBehaviour
{
    [Header("Tracking Target")]
    [SerializeField] private Transform target;

    [Header("Distance & Positioning")]
    [SerializeField] private float distance = 5.0f;
    [SerializeField] private float distanceToEnemy; 
    [SerializeField] private float minDistance = 2.0f;
    [SerializeField] private float maxDistance = 15.0f;
    [SerializeField] private float smoothTime = 0.2f; // Time taken to catch up to the player

    [Header("Rotation Speed")]
    [SerializeField] private float xSpeed = 150.0f;
    [SerializeField] private float ySpeed = 100.0f;

    [Header("Rotation Limits")]
    [SerializeField] private float yMinLimit = -20f;
    [SerializeField] private float yMaxLimit = 80f;

    [SerializeField] private Vector3 lookAtPos;

    public bool lockingOn;

    [SerializeField] private GameObject playerObj;
    [SerializeField] private CharacterController playerController;
    [SerializeField] private Animator anim;
    [SerializeField] private WorldHandler world;
    [SerializeField] private int cameraNumberSlot;
    [SerializeField] private PlayerReferences playerRefs;


    public Player rePlayer;


    public int currentPosition;
    public GameObject viewCone;
    public GameObject closestEnemy;

    private float rotationX = 0.0f;
    private float rotationY = 0.0f;

    private Vector3 currentVelocity = Vector3.zero;
    private Vector3 targetPosition;
    public Vector3 targetOffset = new Vector3(0, 1.5f, 0);

    public List<GameObject> eneInView;
    public PlyrViewPort view;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Vector3 angles = transform.eulerAngles;
        rotationX = angles.y;
        rotationY = angles.x;


        CameraSetup();
        rePlayer = playerRefs.rePlayer;
        

        lockingOn = false;
        view = viewCone.GetComponent<PlyrViewPort>();
        playerController = playerObj.GetComponent<CharacterController>();
        anim = playerObj.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (playerObj == null)
        {
            CameraSetup();
        }


        eneInView = view.coll;
        
        if (rePlayer.GetButtonDown("LockOn") && !lockingOn)
        {
            LockOnStart();
        }

        else if (rePlayer.GetButtonDown("LockOn") && lockingOn)
        {
            freeCamera();

        }

        if (lockingOn == true && closestEnemy == null)
        {
            freeCamera();
        }
        
    }

    private void LateUpdate()
    {
        lookAtPos = target.position + targetOffset;
        
        if (!lockingOn)
        {
            rotationX += rePlayer.GetAxis("LookHoriZontal") * xSpeed * Time.deltaTime;
            rotationY -= rePlayer.GetAxis("LookVertical") * ySpeed * Time.deltaTime;

            // 2. Clamp the vertical rotation so the camera doesn't flip upside down
            rotationY = Mathf.Clamp(rotationY, yMinLimit, yMaxLimit);

            // 3. Handle Zooming with Scroll Wheel
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            distance = Mathf.Clamp(distance - scroll * 5f, minDistance, maxDistance);

            // 4. Calculate the desired rotation and exact position behind the target
            Quaternion rotation = Quaternion.Euler(rotationY, rotationX, 0);
            Vector3 negativeDistance = new Vector3(0.0f, 0.0f, -distance);
            Vector3 desiredPosition = (rotation * negativeDistance) + target.position;

            // 5. Smoothly damp the position to eliminate movement jitter
            transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref currentVelocity, smoothTime);

            // 6. Keep looking at the target
            transform.LookAt(target.position + Vector3.up * 1f); // Added slight vertical offset to look closer to character chest/head
        }

        else if (lockingOn)
        {
            LockingOn(closestEnemy);
            distance = Mathf.Clamp(distance, minDistance, maxDistance);
        }

    }
    public void CameraSetup()
    {
            switch (cameraNumberSlot)
            {
                case 1:
                    playerObj = world.players[0];
                    playerRefs = playerObj.GetComponent<PlayerReferences>();
                    viewCone = playerRefs.viewCone;
                    target = playerObj.transform;
                    break;
                case 2:
                    playerObj = world.players[1];
                    playerRefs = playerObj.GetComponent<PlayerReferences>();
                    viewCone = playerRefs.viewCone;
                    target = playerObj.transform;
                    break;
                case 3:
                    playerObj = world.players[2];
                    playerRefs = playerObj.GetComponent<PlayerReferences>();
                    viewCone = playerRefs.viewCone;
                    target = playerObj.transform;
                    break;
                case 4:
                    playerObj = world.players[3];
                    playerRefs = playerObj.GetComponent<PlayerReferences>();
                    viewCone = playerRefs.viewCone;
                    target = playerObj.transform;
                    break;
                default:
                    break;
            }
        
    }

    public void LockOnStart()
    {
        float distanceToClosestEnemy = Mathf.Infinity;

        for (int i = 0; i < eneInView.Count; i++)
        {
            //distance = Vector3.Distance(eneInView[i].transform.position, playerPosition);
            distanceToEnemy = (eneInView[i].transform.position - target.position).sqrMagnitude;

            if (distanceToEnemy < distanceToClosestEnemy)
            {
                distanceToClosestEnemy = distanceToEnemy;
                closestEnemy = eneInView[i];
                currentPosition = i;
            }
        }

        lockingOn = true;
    }

    public void LockingOn(GameObject enemy)
    {

        playerController.transform.LookAt(enemy.transform);
        
        try
        {
            //transform.LookAt(enemy.transform);
            // Smoothly adjust rotation towards the locked target
            distance = Mathf.Clamp(distance, minDistance, maxDistance);
            Vector3 direction = (enemy.transform.position - transform.position).normalized;
            Quaternion targetRotation = Quaternion.LookRotation(enemy.transform.position - transform.position);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 10f);

            Vector3 desiredPosition = target.position - (transform.forward * distance) + targetOffset;
            transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref currentVelocity, smoothTime);
            //transform.LookAt(lookAtPos);
        }

        catch (Exception e)
        {
            LockOnStart();
        }

        if (rePlayer.GetButtonDown("SwitchLeft"))
        {
            if (currentPosition != 0)
            {
                enemy = eneInView[currentPosition - 1];
                currentPosition = eneInView.IndexOf(enemy);
                closestEnemy = enemy;
                transform.LookAt(enemy.transform);
            }
        }

        else if (rePlayer.GetButtonDown("SwitchRight"))
        {
            if (currentPosition != (eneInView.Count - 1))
            {
                enemy = eneInView[currentPosition + 1];
                currentPosition = eneInView.IndexOf(enemy);
                closestEnemy = enemy;
                transform.LookAt(enemy.transform);
            }
        }

        if (eneInView.Count == 0)
        {
            freeCamera();
        }


    }

    public void freeCamera()
    {

        lockingOn = false;
        transform.LookAt(lookAtPos);
        anim.SetBool("LockedOn", false);
    }
}
