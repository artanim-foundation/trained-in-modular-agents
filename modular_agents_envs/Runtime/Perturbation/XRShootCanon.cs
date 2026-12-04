using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ModularAgents;

public class XRShootCanon : MonoBehaviour
{

    public float wait2start = 0;

    public float  fireEveryMaxSecs=1;

    ManualEvent manualEvent;


    //bool shootingStarted = false;

    void Start()
    {
        manualEvent = GetComponent<ManualEvent>();


    }

    private void Update()
    {
        //if ((wait2start < Time.time) &!shootingStarted)

       if (ControllerManager.Instance.rightPrimaryButtonDown()) // & !shootingStarted)

       // if (XRDeviceControllerControls.ControllerActions.)
        {
            //shootingStarted=true;

            StartCoroutine(fireLoop());
        }
            
                
                
     }


    IEnumerator fireLoop() 
    {
        //for(; ; )
        {
            manualEvent.ManuallyTrigger(System.EventArgs.Empty);
            //Debug.Log("autofirecanon in action");
            yield return new WaitForSeconds(fireEveryMaxSecs );
        }
    
    }
}

