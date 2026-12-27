using System;
using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class SpawnCreature : MonoBehaviour
{
    [SerializeField] GameObject creatureToSpawn;
    [SerializeField] GameObject spawnPoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SpawnTestCreature()
    {
        Instantiate(creatureToSpawn, spawnPoint.transform.position, creatureToSpawn.transform.rotation);
    }
}
