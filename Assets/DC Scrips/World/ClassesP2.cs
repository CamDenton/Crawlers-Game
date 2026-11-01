using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClassesP2 : MonoBehaviour
{

    public GameObject warriorP2;
    public GameObject mageP2;
    public GameObject rogueP2;
    public GameObject rangerP2;
    ManagePlayers manager;
    public Canvas p2WarriorSpec;
    public Canvas p2RogueSpec;
    public Canvas p2RangerSpec;
    public Canvas p2ClassesCanv;

    // Use this for initialization
    void Start()
    {
        manager = GameObject.Find("PlayersManager").GetComponent<ManagePlayers>();
        p2WarriorSpec.enabled = false;
        p2RogueSpec.enabled = false;
        p2RangerSpec.enabled = false; 
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void WarriorSelect()
    {

        manager.playerTwoClass = warriorP2;
        p2ClassesCanv.enabled = false;
        p2RogueSpec.enabled = false;
        p2RangerSpec.enabled = false;
        p2WarriorSpec.enabled = true; 

    }

    public void MageSelect()
    {

        if (manager.twoSelected)
        {
            manager.playerTwoClass = mageP2;
        }
    }

    public void RogueSelect()
    {


        if (manager.twoSelected)
        {
            manager.playerTwoClass = rogueP2;
            p2ClassesCanv.enabled = false;
            p2WarriorSpec.enabled = false;
            p2RangerSpec.enabled = false;
            p2RogueSpec.enabled = true; 
        }

    }

    public void RangerSelect()
    {

        if (manager.twoSelected == true)
        {
            manager.playerTwoClass = rangerP2;
            p2RogueSpec.enabled = false;
            p2WarriorSpec.enabled = false;
            p2RangerSpec.enabled = true; 
        }

    }
}
