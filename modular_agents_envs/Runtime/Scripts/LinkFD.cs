using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Mujoco;

using ModularAgents.Kinematic.Mujoco;


public class LinkFD : MonoBehaviour //, IKinematicReference
{

    public
    Avatar referenceAvatar;

    public
    GameObject referenceRootGameObject;

    public
    Avatar mjAvatar;

    public
    MjFreeJoint mjHumanoidRoot;


    private MjFiniteDifferenceManager manager;

    Transform[] skeletonTransformsInHumanoidDef;





    string mjFDjointPrefix="FD_";


    //public Transform tempThing;
    //public MjFiniteDifferenceBody tempSelection = null;

    // Editor scripts ////////////////////////////////////////////////////////////////////////////////////////////////////

    public void AddFDManagerAndFirstFDJoint()
    {
        var check = referenceRootGameObject.GetComponent<MjFiniteDifferenceBody>();
        if (!check) { 
            check = referenceRootGameObject.AddComponent<MjFiniteDifferenceBody>();
            check.PairedBody = mjHumanoidRoot.GetComponentInParent<MjBody>();

        }
        if(!manager) 
        { 
            manager = referenceRootGameObject.transform.parent.gameObject.AddComponent<MjFiniteDifferenceManager>();
            manager.pairedRootJoint = mjHumanoidRoot;
            manager.animationRoot = check;

        }
    }

    public void AddFiniteDifferenceManagerBodiesAndJoints()
    {

       // AddFDManagerAndFirstFDJoint();


        MjBody rootMjBody = mjHumanoidRoot.GetComponentInParent<MjBody>();
        MjBody[] ragdollBoneCandidates = rootMjBody.GetComponentsInChildren<MjBody>();

        HumanBone[] ragdollBones = mjAvatar.humanDescription.human;
        MjBody[] ragdollJointsInHumanoidDef = ragdollBoneCandidates.Where(x => ragdollBones.Any(b => b.boneName.Equals(x.name))).ToArray();
        Debug.Log($"skeleton transforms are of size: {ragdollJointsInHumanoidDef.Length} and the candidates where {ragdollBoneCandidates.Length}");//debuging, these are 21 MjBody, instead of 31 in the ragdoll 



        HumanBone[] skeletonBones = referenceAvatar.humanDescription.human;
        Transform[] skeletonTransformCandidates = referenceRootGameObject.GetComponentsInChildren<Transform>();
        skeletonTransformsInHumanoidDef = skeletonTransformCandidates.Where(x => skeletonBones.Any(b => b.boneName.Equals(x.name))).ToArray(); //debuging, these are 22 transforms, instead of 91 in the skeleotn tested

        //Debug.Log($"skeleton transforms are of size: {skeletonTransformsInHumanoidDef.Length} and the candidates where {skeletonTransformCandidates.Length}");

        foreach (MjBody mjBody in ragdollJointsInHumanoidDef)
        {
            MjFiniteDifferenceBody mjFDBody = MatchSkeletonBone(mjBody);
            MatchFDJoint(mjBody, mjFDBody);
        }


    }

    public void AlignMjBodyToFDSkeleton()
    {

        //Align1MjBodyToFDSkeleton(referenceRootGameObject.GetComponent<MjFiniteDifferenceBody>());


        MjFiniteDifferenceBody b_root = referenceRootGameObject.GetComponent<MjFiniteDifferenceBody>();
        Transform pair = b_root.PairedBody.transform;

        pair.position = b_root.transform.position;
        // pair.rotation = b_root.transform.rotation;//don't do this because they might not have the same default orientation

        Align1MjBodyToFDSkeleton(b_root);


        MjFiniteDifferenceBody[] FdBodies= referenceRootGameObject.GetComponentsInChildren<MjFiniteDifferenceBody>().OrderBy(b => b.PairedBody.MujocoId).ToArray();

        foreach (MjFiniteDifferenceBody b in FdBodies)
        {


            Align1MjBodyToFDSkeleton(b);



        }



    }



    public void Align1MjBodyToFDSkeleton(MjFiniteDifferenceBody b)
    {

        //MjBody pair = b.PairedBody;
        Transform pair = b.PairedBody.transform;


        //foreach (Transform child in pair.transform)



        //Transform[] allsons = pair.GetComponentsInChildren<Transform>().Where(x => x.name != b.name).ToArray();
        Transform[] allsons = pair.GetComponentsInChildren<Transform>().Where(x => x.GetComponent<MjBody>()==null).ToArray();


        Vector3[] poss = new Vector3[allsons.Length];
        Quaternion[] rots = new Quaternion[allsons.Length];
        

        //Vector3[] poss = new Vector3[transform.childCount];
        //Quaternion[] rots = new Quaternion[transform.childCount];



        //for (int i = 0, count = transform.childCount; i < count; i++)
        for (int i = 0, count = allsons.Length; i < count; i++)
        {

            //poss[i] = transform.GetChild(i).position.CopyValues();
            //rots[i] = transform.GetChild(i).rotation.CopyValues();

            poss[i] = allsons[i].position.CopyValues();
            rots[i] = allsons[i].rotation.CopyValues();
            
            //allsons[i].parent = tempThing;
        }



        //Quaternion check = pair.rotation.CopyValues();

        pair.position = b.transform.position;
        pair.rotation = b.transform.rotation;



       // Debug.Log("for game object " + pair.name + "I went from: " + check + " to  " + pair.rotation);

        //for (int i = 0, count = transform.childCount; i < count; i++)
        for (int i = 0, count = allsons.Length; i < count; i++)
        {

            //transform.GetChild(i).position = poss[i];
            //transform.GetChild(i).rotation = rots[i];


            allsons[i].position = poss[i];
            allsons[i].rotation = rots[i];
        }
        

        /*
        foreach (Transform child in pair.transform)
        {
            child.parent = tempThing;
        
        }


        pair.rotation = b.transform.rotation;



        foreach (Transform child in tempThing)
        {
            child.parent = pair;

        }*/




    }






    MjFiniteDifferenceBody MatchSkeletonBone(MjBody mjBody)
    {

        string mjHumanoidName = mjAvatar.humanDescription.human.First(x => x.boneName.Equals(mjBody.name)).humanName;


        //we select the skeletonTransformCandidates whose name are in the avatar boneNames:
        //Transform[] skeletonTransforms = skeletonTransformCandidates.Where(x => skeletonBones.Any(b => b.humanName.Equals(mjHumanoidName))).ToArray();


        string nameOfSkeletonTransform= referenceAvatar.humanDescription.human.FirstOrDefault(x => x.humanName.Equals(mjHumanoidName)).boneName;
        Transform matchingSkeletonBone = skeletonTransformsInHumanoidDef.FirstOrDefault(x => x.name.Equals(nameOfSkeletonTransform)).transform;

      
        MjFiniteDifferenceBody finiteDifferenceBody = matchingSkeletonBone.GetComponent<MjFiniteDifferenceBody>();
        if (finiteDifferenceBody == null)
        {
            finiteDifferenceBody = matchingSkeletonBone.gameObject.AddComponent<MjFiniteDifferenceBody>();
            //Debug.Log($"Added a MjFinteDifferenceBody to: {matchingSkeletonBone.name}");
        }
        else
        {
            //Debug.Log($"Found a MjFinteDifferenceBody to: {matchingSkeletonBone.name}");
        }

        finiteDifferenceBody.PairedBody = mjBody;


        
        return finiteDifferenceBody;


    }


        void MatchFDJoint(MjBody mjBody, MjFiniteDifferenceBody finiteDifferenceBody)
    {
        MjBaseJoint[] ragdollJoints = mjBody.GetTheseBodyChildComponents<MjBaseJoint>().ToArray();
        foreach (var joint in ragdollJoints)
        {
            MjFiniteDifferenceJoint[] skeletonFDJoints= finiteDifferenceBody.GetBodyChildComponents<MjFiniteDifferenceJoint>().ToArray();
            if (ragdollJoints.Length == skeletonFDJoints.Length) //this means we already added them
                Debug.LogWarning($"already found FDJoints for:{joint.name} ");
            else 
            {
                MjFiniteDifferenceJoint finiteDifferenceJoint = new GameObject(mjFDjointPrefix + joint.name).AddComponent<MjFiniteDifferenceJoint>();
                finiteDifferenceJoint.PairedJoint = joint;
                //finiteDifferenceJoint.transform.SetLocalPositionAndRotation(joint.transform.localPosition, joint.transform.localRotation);
                finiteDifferenceJoint.transform.SetPositionAndRotation(joint.transform.position, joint.transform.rotation);//this guarantees alignment even if the MjBody and the kseleton have transforms that are not aligned.
                finiteDifferenceJoint.transform.parent = finiteDifferenceBody.transform;
              
            }
        }
        //once each FDJoint has a linked joint it is convenient to reset the entire hierarchy:
        //manager.CopyStateToPairedTree();

    }



}




public static class ExtensionsLinkFD
{


    public static IEnumerable<T> GetTheseBodyChildComponents<T>(this MjBaseBody body) where T : MjComponent
    {
        foreach (var childComponent in body.GetComponentsInChildren<T>())
        {
            if (MjHierarchyTool.FindParentComponent<MjBaseBody>(childComponent) == body) yield return childComponent;
        }



    }





    public static Vector3 CopyValues(this Vector3 d) 
    {

        Vector3 v = new Vector3();
        v.x = d.x;
        v.y = d.y;
        v.z = d.z;
        return v;

    }

    public static Quaternion CopyValues(this Quaternion q1)
    {

        Quaternion q = new Quaternion();
        q.x = q1.x;
        q.y = q1.y;
        q.z = q1.z;
        q.w = q1.w;
        return q;


    }

}


