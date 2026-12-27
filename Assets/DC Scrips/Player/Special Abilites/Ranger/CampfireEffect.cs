using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CampfireEffect : MonoBehaviour {

    public float healAmount;
    public float buffAmount; 
    public float campDuration; 
    public GameObject[] monsterList;
    public GameObject[] spawnPoints;
    public GameObject chosenMonster;
    public GameObject chosenSpawner;
    public GameObject campFireObject;
    public GameObject parentObj; 
    public ParticleSystem campFirePart;
    public bool isAtkBuff;
    public bool isInttBuff;
    public bool isArmBuff;
    public bool isSpeedBuff;
    public bool campEnd;
    public List<GameObject> campingPlayers;
    public List<string> buffedStats; 
    int monsterSlot;
    int spawnSlot; 

	// Use this for initialization
	void Start () {

        campingPlayers = new List<GameObject>();
        //campFirePart = campFireObject.GetComponentInChildren<ParticleSystem>();
        parentObj = this.gameObject;
        /*monsterList = new GameObject[4];
        spawnPoints = new GameObject[4];*/

        if(isAtkBuff)
        {
            buffedStats.Add("Attack");
        }

        if (isInttBuff)
        {
            buffedStats.Add("Intelligence");
        }

        if (isArmBuff)
        {
            buffedStats.Add("Armor");
        }

        if (isSpeedBuff)
        {
            buffedStats.Add("Speed");
        }

        //StartCoroutine(SpawnTimer());
        healAmount = 2;
        Invoke("ActiveBuff", 3);
        StartCoroutine(ActiveHealing());
	}
	
	// Update is called once per frame
	void Update () {
		if(campEnd)
        {
            RemoveCamp(parentObj);
        }
	}

    public void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            campingPlayers.Add(other.gameObject);
        }
         
    }

    public void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            campingPlayers.Remove(other.gameObject);
        }
    }

    

    /*public IEnumerator SpawnTimer()
    {
        yield return new WaitForSeconds(campDuration / 2);
        monsterSlot = Random.Range(0, 3);
        chosenMonster = monsterList[monsterSlot];
        healAmount = healAmount * 2;
        Debug.Log("Monster Slot choice is " + monsterSlot);
        spawnSlot = Random.Range(0, 3);
        chosenSpawner = spawnPoints[spawnSlot];
        Debug.Log("Spawn Slot choice is " + spawnSlot);

        Instantiate(chosenMonster, chosenSpawner.transform.position, gameObject.transform.rotation);
        FireColorChange();
        ActiveBuff();
    }*/

    public IEnumerator ActiveHealing()
    {
        for (int i = 0; i <= campDuration; i++)
        {
            foreach (GameObject players in campingPlayers)
            {
                players.GetComponent<StatusStates>().Heal(1, healAmount);
            }
            yield return new WaitForSeconds(1);
        }

        campEnd = true; 
        
    }

    public void ActiveBuff()
    {
            foreach (GameObject players in campingPlayers)
            {
                players.GetComponent<StatusStates>().PowerUp(60, buffAmount, buffedStats.ToArray());
            }

    }

    public void FireColorChange()
    {
        ParticleSystem.MainModule main = campFirePart.main;

        main.startColor = new Color(51, 4, 0, 255);


    }

    public void RemoveCamp(GameObject camp)
    {
        Destroy(camp);
    }
}

