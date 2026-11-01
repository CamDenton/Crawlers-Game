using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlyrViewPort : MonoBehaviour
{
    public List<GameObject> coll;
    public LayerMask layer; 
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(coll.Count >= 1)
        {
            for (int i = 0; i < coll.Count; i++)
            {
                //Debug.Log("Target of index " + i + " is called" + i.ToString);
                if (coll[i] == null)
                {
                    coll.RemoveAt(i);
                }
            }
        }
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Enemy")
        {
            coll.Add(other.gameObject);
        }
        
    }

    private void OnTriggerExit(Collider other)
    {
        if(other.gameObject.tag == "Enemy")
        {
            coll.Remove(other.gameObject);
        }
        
    }

}
