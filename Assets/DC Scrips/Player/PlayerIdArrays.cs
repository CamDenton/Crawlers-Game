using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[DefaultExecutionOrder(-200)]
public class PlayerIdArrays : MonoBehaviour
{
    public int[] playerIDs; 
    // Start is called before the first frame update

    private void Awake()
    {
        playerIDs = new int[] { 0, 1, 2, 3 };
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
