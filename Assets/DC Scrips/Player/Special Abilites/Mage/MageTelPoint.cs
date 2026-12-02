using System;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class MageTelPoint : MonoBehaviour
{
    [SerializeField] int pointTimer;
    public MageTeleport teleport;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void RemovePoint()
    {
        teleport.fullTeleportList.Remove(gameObject);
        Destroy(gameObject);
    }
}
