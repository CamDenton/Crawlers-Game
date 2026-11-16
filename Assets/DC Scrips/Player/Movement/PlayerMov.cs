using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Rewired;

[RequireComponent(typeof(CharacterController))]
public class PlayerMov : PlayerMovBase {

    public float speed;
    public float currentSpeed;
    public float sprintCost = 2;
    public float rotationSpeed = 5.0f;
    CharacterController controller;
    [SerializeField] float translation = 0f;
    [SerializeField] float strafe = 0f;
    public string horizontal; /*"HorizontalP1";*/
    public string vertical; /*"VerticalP1"*/
    public string sprint;/*"SprintP1"*/
    [SerializeField] private Vector3 velocity;
    [SerializeField] private Vector3 direction;
    [SerializeField] private Vector3 lastDirection;
    [SerializeField] private Quaternion objRotation;
    [SerializeField] private Vector3 camForward;
    [SerializeField] private Vector3 camRight;
    [SerializeField] private Quaternion playerRotation;

    public GameObject cameraObj; 

    public GameObject groundCheck;
    public float GroundRadius;
    public LayerMask groundLayer;

    PlayerStats stats;

    public int playerID;
    public GameObject pidArray;
    public Player rePlayer;
    public PlayerIdArrays ids;
    public bool isGrounded; 
    public Vector3 moveVector;
    Animator pAnim;
 
    private void Awake()
    {
     
    }
    // Use this for initialization
    void Start () {

        pidArray = GameObject.Find("PlayerIdArray");
        cameraObj = GameObject.Find("PlayerOneCamera");
        ids = pidArray.GetComponent<PlayerIdArrays>();
        playerID = ids.playerIDs[0];
        rePlayer = ReInput.players.GetPlayer(playerID);

        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        stats = GetComponent<PlayerStats>();
        speed = stats.playerClassType.Speed;
        currentSpeed = speed;
        stats.CurrentStamina = stats.MaxStamina;
        pAnim = gameObject.GetComponent<Animator>();
        objRotation = transform.rotation;

        GroundRadius = 0.5f;
         


    }
	
	// Update is called once per frame
	void Update () {

        moveVector.x = rePlayer.GetAxis("MoveHorizontal");
        moveVector.y = rePlayer.GetAxis("MoveVertical");

        #region Gravity Controls
        velocity.y += Physics.gravity.y * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
        isGrounded = Physics.CheckSphere(groundCheck.transform.position, GroundRadius, groundLayer, QueryTriggerInteraction.Ignore);

        if(isGrounded && velocity.y < 0)
        {
            velocity.y = 0f;
        }

        //Debug.Log("Velocity is " + velocity);
        Debug.Log("Am I grounded? " + isGrounded);


        #endregion
        camForward = cameraObj.transform.forward;
        camRight = cameraObj.transform.right;
        camForward.y = 0f;
        camRight.y = 0f;

        camForward.Normalize();
        camRight.Normalize();

        direction = (camForward * moveVector.y) + (camRight * moveVector.x);

        objRotation.x = 0f;
        controller.Move(direction * Time.deltaTime * currentSpeed);

        if (lastDirection == Vector3.zero)
        {
            playerRotation = Quaternion.LookRotation(direction, Vector3.zero);
            objRotation = Quaternion.Slerp(objRotation, playerRotation, rotationSpeed * Time.deltaTime);
        }

        else
        {
            playerRotation = Quaternion.LookRotation(lastDirection, Vector3.zero);
            objRotation = Quaternion.Slerp(objRotation, playerRotation, rotationSpeed * Time.deltaTime);
        }
        //playerRotation = Quaternion.LookRotation(direction,Vector3.zero);
        //objRotation = Quaternion.Slerp(objRotation, playerRotation, rotationSpeed * Time.deltaTime);

        if (moveVector.x == 0 && moveVector.y == 0)
        {
            return;
        }

        else
        {
            transform.rotation = objRotation;
            lastDirection = direction;
        }
        


        //speed = Mathf.Clamp(speed, 0, 16);

        if (rePlayer.GetButton("Sprint") && rePlayer.GetAxis("MoveVertical")  > 0 && stats.CurrentStamina > 0)
        {
            stats.sprinting = true;
            Sprint();
            stats.CurrentStamina = stats.CurrentAttack - sprintCost * Time.deltaTime;
        }

        else
        {
            stats.sprinting = false; 
            currentSpeed = speed;  
        }

        if (pAnim.GetCurrentAnimatorStateInfo(0).IsName("Attack 1") || pAnim.GetCurrentAnimatorStateInfo(0).IsName("Attack 2"))
        {
            IsAttacking();
        }

        else
        {
            NotAttacking();
        }

        

    }

    public void IsAttacking()
    {
        speed = 0f;
    }

    public void NotAttacking()
    {
        speed = stats.playerClassType.Speed;
    }

    

    public override void Sprint()
    {
        currentSpeed = speed * 2;

    }

    private void OnDrawGizmos()
    {
        if(groundCheck == null)
        {
            return;
        }
        Gizmos.DrawSphere(groundCheck.transform.position, GroundRadius);
    }




}
