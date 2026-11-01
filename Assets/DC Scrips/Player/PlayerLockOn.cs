using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using Rewired;

public class PlayerLockOn : MonoBehaviour
{
    public GameObject lockOnZone;
    public Dictionary<GameObject, float> lockOnTargets;
    public GameObject currentTarget;
    public Vector3 midpoint;
    public GameObject playerObject;
    public float objDistance;
    float closestObjValue;
    GameObject closestObj;
    public GameObject pidArray;
    public PlayerIdArrays ids;

    int rePlayerID; 
    Player controls;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lockOnZone = this.gameObject;
        lockOnTargets = new Dictionary<GameObject, float>();
        ids = pidArray.GetComponent<PlayerIdArrays>();
        rePlayerID = ids.playerIDs[0];
        controls = ReInput.players.GetPlayer(rePlayerID);
    }

    // Update is called once per frame
    void Update()
    {
        if (controls.GetButtonDown("LockOn"))
        {
            LockOn();
        }

        else
        {

        }
    }

    public void LockOn()
    {
        
        if (lockOnTargets.Count > 0)
        {
            foreach (var target in lockOnTargets.ToList())
            {
                objDistance = Vector3.Distance(playerObject.transform.position, target.Key.transform.position);
                lockOnTargets[target.Key] = objDistance;
            }

            closestObjValue = lockOnTargets.Values.Min();

            foreach (var target in lockOnTargets.ToList())
            {
                if (target.Value <= closestObjValue)
                {
                    closestObj = target.Key;
                }
            }

            currentTarget = closestObj;

            Debug.Log("The Current target is " + currentTarget.name);
        }
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Enemy")
        {
            lockOnTargets.Add(other.gameObject, 0);

        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Enemy")
        {
            lockOnTargets.Remove(other.gameObject);

        }
    }
}
