using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyTemEffect : MonoBehaviour
{
    public int destroyTime;
    public GameObject destroyEff;
 

    // Start is called before the first frame update
    void Start()
    {
        Invoke("RemoveObject", destroyTime);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void RemoveObject()
    {   
        //Instantiate(destroyEff, this.gameObject.transform.position, gameObject.transform.rotation);
        Destroy(this.gameObject);
    }

    private void OnDestroy()
    {
        CancelInvoke();
    }
}
