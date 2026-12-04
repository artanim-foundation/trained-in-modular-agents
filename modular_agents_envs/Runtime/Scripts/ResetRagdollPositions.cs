using Mujoco;
using Mujoco.Extensions;
using System;
using UnityEngine;

public class ResetRagdollPositions : TrainingEventHandler
{
    [Header("To Reset when training")]
    [Tooltip("If not null, it will reset the training in the position of this game object")]
    public Transform initialPosition;

    public
   MjFreeJoint mjPuppetRoot;


    public
    MjFreeJoint mjRagdollRoot;
    public
     Transform referenceRoot;
    public override EventHandler Handler => HandleSetup;

    public void ResetPosition()
    {
        if (initialPosition != null)
        {
            //referenceRoot.parent.position = initialPosition.position;



            MjState.TeleportMjRoot(mjPuppetRoot, initialPosition.position, mjPuppetRoot.transform.rotation);
            MjState.TeleportMjRoot(mjRagdollRoot, initialPosition.position, mjPuppetRoot.transform.rotation);




        }


    }


    public virtual unsafe void HandleSetup(object sender, EventArgs eventArgs)
    {
       ResetPosition();





    }



}
