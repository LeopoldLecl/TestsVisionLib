using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

public class ModelTargetBehaviour : ModelTargetBehaviourBase
{


    private void Awake()
    {
        AddEventListener(Void3DEvent.FIND, OnFind);
        AddEventListener(Void3DEvent.LOST, OnLost);
    }

    public void StartTracking()
    {
	base.StartTracking();
    }

    private void OnFind( Void3DEvent evt)
    {
        //Debug.Log("---ModelTargetBehaviour + OnFind");
       
        
        //Add your logic...
    }


    private void OnLost(Void3DEvent evt)
    {
        //Debug.Log("---ModelTargetBehaviour + OnLost");
        //Add your logic...

    }

}
