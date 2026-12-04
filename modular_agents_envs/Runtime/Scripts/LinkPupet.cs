using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Mujoco;
using ModularAgents.Kinematic.Mujoco;
using System.IO.Compression;




public class LinkPupet : MonoBehaviour //, IKinematicReference
{

    public
    Avatar referenceAvatar;

    public
    GameObject referenceRootGameObject;

    public
    Avatar mjAvatar;

    public
    MjFreeJoint mjHumanoidRoot;


    //public
    //bool alignMjBodyRotations = false;



    public Transform pupetRagdollRoot;

    Material pupetMaterial;

    private Transform weldRoot;
    private string weld_prefix = "weld_";
    private Transform MocapBodiesRoot;
    Transform renamedRagdollRoot;
    private string pupet_prefix = "P_";

    private string mocap_bodies_prefix = "Mocap_";




    public Transform PupetRagdollRoot { get => pupetRagdollRoot; set => pupetRagdollRoot = value; }
    public string Pupet_prefix { get => pupet_prefix; set => pupet_prefix = value; }

    Transform Mujoco_components_root {get => mjHumanoidRoot.transform.parent.parent; }
    public Material PupetMaterial { get => pupetMaterial; set => pupetMaterial = value; }

    //MjBody[] ragdollBodies;


    public Transform[] sT;
    public Transform[] bT;
    public void MatchRagdollMjBodyToRefSkeleton()
    {


        HumanBone[] skeletonBones = referenceAvatar.humanDescription.human;
        Transform[] skeletonTransformCandidates = referenceRootGameObject.GetComponentsInChildren<Transform>();

        //we select the skeletonTransformCandidates whose name are in the avatar boneNames:
        sT = skeletonTransformCandidates.Where(x => skeletonBones.Any(b => x.name == b.boneName)).ToArray();



        HumanBone[] ragdollBones = mjAvatar.humanDescription.human;
        //MjBody[] ragdollCandidates = mjHumanoidRoot.ParentBody.GetComponentsInChildren<MjBody>();
        MjBody[] ragdollCandidates = mjHumanoidRoot.transform.parent.GetComponentsInChildren<MjBody>();

        //bT = ragdollCandidates.Where(x => ragdollBones.Any(b => x.name == b.boneName)).Select(x => x.transform).ToArray();



            List<MjBody> ragdollBodyList = new List<MjBody>();
            foreach (Transform t in sT)
            {
            //Debug.Log("looking for a ragdoll body called: " + pupet_prefix + b.name);

            //A. we find the humanoid name corresponding to the bone:
            HumanBone skeletonBone = skeletonBones.First(x => x.boneName.Equals(t.name));

            //B. then we find the ragdoll bone name:
            HumanBone ragdollBone = ragdollBones.First(x => x.humanName.Equals(skeletonBone.humanName));
            

            //C. we find the equivalent ragdoll transform

                MjBody[] bodyC = ragdollCandidates.Where(x => x.name.Equals(ragdollBone.boneName)).ToArray();
                if (bodyC.Length == 1)
                {
                    ragdollBodyList.Add(bodyC[0]);
                   
                }
                else
                    Debug.LogWarning("I have " + bodyC.Length + " candiddates for a  ragodll equivalent to skeleton joint: " + t.name);

            }
            
            bT = ragdollBodyList.Select(x => x.transform).ToArray();



      



    }




    // Editor scripts ////////////////////////////////////////////////////////////////////////////////////////////////////

    public void AlignRagdollMjBodyToRefSkeleton()
    {

        MatchRagdollMjBodyToRefSkeleton();
        int i = 0;
        foreach (Transform t in sT)
        {
            MatchPosition(t, bT[i]);
            i++;
        
        }



        //Align1MjBodyToFDSkeleton(referenceRootGameObject.GetComponent<MjFiniteDifferenceBody>());
        /*

        HumanBone[] skeletonBones = referenceAvatar.humanDescription.human;
        Transform[] skeletonTransformCandidates = referenceRootGameObject.GetComponentsInChildren<Transform>();

        //we select the skeletonTransformCandidates whose name are in the avatar boneNames:
        Transform[] skeletonTransforms = skeletonTransformCandidates.Where(x => skeletonBones.Any(b => x.name == b.boneName)).ToArray();

        Transform b_root = referenceRootGameObject.transform;



        HumanBone[] ragdollBones = mjAvatar.humanDescription.human;
        //MjBody[] ragdollCandidates = mjHumanoidRoot.ParentBody.GetComponentsInChildren<MjBody>();
        MjBody[] ragdollCandidates = mjHumanoidRoot.transform.parent.GetComponentsInChildren<MjBody>();

        MjBody[] ragdollBodies = ragdollCandidates.Where(x => ragdollBones.Any(b => x.name == b.boneName)).ToArray();

        Debug.Log("I have " + ragdollBodies.Count() + " ragdoll bodies to align");





        //Transform pair = ragdollBodies.FirstOrDefault(x => x.name == b_root.name).transform;
        Transform pair = mjHumanoidRoot.transform.parent;

        
       
        MatchPosition(b_root, pair);



       // MjFiniteDifferenceBody[] FdBodies = referenceRootGameObject.GetComponentsInChildren<MjFiniteDifferenceBody>().OrderBy(b => b.PairedBody.MujocoId).ToArray();

        foreach (Transform sTran in skeletonTransforms)
        {

            //we find the equivalent bone Name:

            string humanoidNameInSkeleton = skeletonBones.FirstOrDefault(x => x.boneName == sTran.name).humanName;
            string boneNameInRagdoll = ragdollBones.FirstOrDefault(x => x.humanName == humanoidNameInSkeleton).boneName;


            if(boneNameInRagdoll==null)
                Debug.LogError("Recheck the definitions of the avatars, I did not find a bone in the ragdoll equivalent to " + sTran.name );

            if (boneNameInRagdoll.Length < 2)
                Debug.LogWarning("Recheck the definitions of the avatars, for " + sTran.name + "  I did NOT find anything clear: " + boneNameInRagdoll);

            else
            {

                Debug.Log("checking for a ragdollbdy with name: " + boneNameInRagdoll);
                Transform mjB = ragdollBodies.FirstOrDefault(x => x.name == boneNameInRagdoll).transform;
                //Align1MjBodyToAnimSkeleton(b, mjB);
                MatchPosition(sTran, mjB);
            }


        }
        */

        

        //MjBody[] puppetBodies;
        if (pupetRagdollRoot == null)
            Debug.Log("I don't have a puppet to align to the ragdoll, so I don't");
        else
        {

            Debug.Log("I align the puppet from the root: " + pupetRagdollRoot.name);

            MjBody[] puppetCandidates = pupetRagdollRoot.transform.parent.GetComponentsInChildren<MjBody>();


            //List<MjBody> puppetBodyList = new List<MjBody>();
            foreach (Transform b in bT)
            {
                Debug.Log("looking for a puppet body called: " + pupet_prefix + b.name);
                MjBody[] puppetBodiesC = puppetCandidates.Where(x => x.name.Equals(pupet_prefix + b.name)).ToArray();
                if (puppetBodiesC.Length == 1)
                {
                    //puppetBodyList.Add(puppetBodiesC[0]);
                    MatchPosition(b.transform, puppetBodiesC[0].transform);
                    //puppetBodiesC[0].transform.position = b.transform.position;
                }
                else
                    Debug.LogWarning("I have a puppet root but I have" + puppetBodiesC.Length + " candiddates for a   puppet equivalent to ragdoll body: " + b.name);

            }

            //puppetBodies = puppetBodyList.ToArray();

        }

        


    }


    public void MatchPosition(Transform source, Transform destination)
    { 
        destination.position = source.position;
    
    
    
    }




    //This  aligns rotations of everything, and it is a mess.
    /*
    public void Align1MjBodyToAnimSkeleton(Transform b, Transform pair)
    {



    
  

        Transform[] allsons = pair.GetComponentsInChildren<Transform>().ToArray();
        


        Vector3[] poss = new Vector3[allsons.Length];
        Quaternion[] rots = new Quaternion[allsons.Length];


        for (int i = 0, count = allsons.Length; i < count; i++)
        {

     

            poss[i] = allsons[i].position.CopyValues();

            rots[i] = allsons[i].rotation.CopyValues();

      
        }



        //Quaternion check = pair.rotation.CopyValues();

        pair.position = b.transform.position;
        if (alignMjBodyRotations)
            pair.rotation = b.transform.rotation;


        // Debug.Log("for game object " + pair.name + "I went from: " + check + " to  " + pair.rotation);

        //for (int i = 0, count = transform.childCount; i < count; i++)
        for (int i = 0, count = allsons.Length; i < count; i++)
        {

            bool doTheUpdate = true;
            //we don't want to mess with the MjBodies that are in the skeleton (but yes with the ones that 

            MjBody check = allsons[i].GetComponent<MjBody>();
            if (check != null)
            {
                if (ragdollBodies.FirstOrDefault(x => x.name.Equals(check.name)))
                {
                    doTheUpdate = false;
                    //Debug.Log($"when updating ragdoll bone {pair.name} I am ignoring {check.name} ");
                }
            }

            if(doTheUpdate)
            { 
             allsons[i].position = poss[i];
             allsons[i].rotation = rots[i];
            }
        }
    
    

    }
    */


    public void RemoveJointOffsets()
    {

        MjBaseJoint[] joints = mjHumanoidRoot.transform.parent.GetComponentsInChildren<MjBaseJoint>();

        foreach (MjBaseJoint joint in joints)
            joint.transform.localPosition = Vector3.zero;





    }




    public void CreatePupetfromRagdoll()
        {

        if (pupetRagdollRoot != null)
        {
            Debug.LogWarning("there is already a Pupet assigned, I am not creating another one");
            return;
        
        }

        GameObject pupet = GameObject.Instantiate(mjHumanoidRoot.transform.parent.gameObject);
            
        pupet.transform.parent = Mujoco_components_root;

        Debug.Log("the name of the pupet before is: " + pupet.transform.name);
            
        pupetRagdollRoot = pupet.transform;

        foreach (var a in pupet.GetComponentsInChildren<Transform>())
        {
            //a.name = a.name.TrimStart(t.prefixToCut.ToCharArray());
            a.name = pupet_prefix + a.name;
        }

        //pupet.transform.name.Replace("(Clone)", "");//it doesn't work
        pupet.transform.name = pupet_prefix + mjHumanoidRoot.transform.parent.name;

        Debug.Log("the name of the pupet after is: " + pupet.transform.name);

        if(pupetMaterial != null)
        foreach (var mr in pupet.transform.GetComponentsInChildren<MeshRenderer>())
        {
            mr.material = pupetMaterial;
        }

    }



    public void CreateMocapBodies()
    {

        if (!weldRoot)
        { 
            weldRoot = new GameObject("Welds").transform;
            weldRoot.parent = Mujoco_components_root;
        }


        if (!MocapBodiesRoot)
        {
            MocapBodiesRoot = new GameObject("Mocap Bodies").transform;
            MocapBodiesRoot.parent = Mujoco_components_root;
        
        }


        HumanBone[] skeletonBones = referenceAvatar.humanDescription.human;
        Transform[] skeletonTransformCandidates = referenceRootGameObject.GetComponentsInChildren<Transform>();


        //we select the skeletonTransformCandidates whose name are in the avatar boneNames:
        List<Transform> skeletonTransforms= skeletonTransformCandidates.Where(x => skeletonBones.Any(b => x.name == b.boneName)).ToList();


        var candidates = pupetRagdollRoot.GetComponentsInChildren<MjBody>();

        

        foreach (HumanBone b in skeletonBones)
        {
            Transform t = skeletonTransforms.First(x => x.name.Equals(b.boneName));

                
            var go = new GameObject(mocap_bodies_prefix + Utils.SegmentName(t.name));
            go.transform.position = t.position;
            go.transform.rotation = t.rotation;
            var mocapBd = go.AddComponent<MjMocapBody>();
            go.transform.parent = MocapBodiesRoot;

            var wGo = new GameObject(weld_prefix + Utils.SegmentName(t.name));
            wGo.transform.parent = weldRoot;
            var mjW = wGo.AddComponent<MjWeld>();
            mjW.Body1 = mocapBd;


            HumanBone[] ragdollBones = mjAvatar.humanDescription.human;
            string ragdollBoneName = ragdollBones.FirstOrDefault(x => x.humanName.Equals(b.humanName)).boneName;

            if (ragdollBoneName == "")
                Debug.LogWarning("I could not find a bone Name in the ragdoll avatar equivalent to " + b.boneName + "in humanoid considered: " + b.humanName);

            //Debug.Log("check if I have an object in the pupet matching the mocap body: " + go.name + " and weld: " + wGo.name + " for: " + t.name + " lloking for object with name: " + pupet_prefix + ragdollBoneName);

            mjW.Body2 = candidates.FirstOrDefault(x => x.name.Equals(pupet_prefix + ragdollBoneName));

            /*foreach (MjBody candidate in candidates)
            {
                if (candidate.name.Equals(pupet_prefix + ragdollBoneName))                    
                        mjW.Body2 = candidate;
            }*/

            if(mjW.Body2==null)
            {

                Debug.Log("There was a problem linking : " + go.name + " and weld: " + wGo.name + " for: " + t.name + " hence I remove the weld and the mocapBody");

                DestroyImmediate(wGo);
                DestroyImmediate(go);
            }
        }


    }

}


