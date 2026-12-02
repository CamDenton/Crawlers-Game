using GameFlow;
using Rewired;
using System.Collections.Generic;
using UnityEngine;

public class WorldHandler : MonoBehaviour
{
    public GameObject[] players;
    public GameObject[] cameras;

    public List<GameObject> objects;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        int index = 0;
        foreach (GameObject player in players)
        {
            switch (index)
            {
                case 0:
                    player.GetComponent<PlayerReferences>().playerSlot = 0;
                    break;
                case 1:
                    player.GetComponent<PlayerReferences>().playerSlot = 1;
                    break;
                case 2:
                    player.GetComponent<PlayerReferences>().playerSlot = 2;
                    break;
                case 3:
                    player.GetComponent<PlayerReferences>().playerSlot = 3;
                    break;
                default:
                    break;
            }
            index++;
        }
        
            
        
    }
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
