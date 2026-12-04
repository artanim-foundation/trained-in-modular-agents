

#define FD

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mujoco;
using Mujoco.Extensions;
using System.Linq;
using ModularAgents.DeepMimic;


#if UNITY_EDITOR

using UnityEditor;
using UnityEditor.Animations;

#endif

//using ModularAgents.Kinematic.Mujoco;
//using ModularAgents.MotorControl.Mujoco;
using ModularAgents.MotorControl;
using System;
using System.IO;


public enum EnvironmentConstraints
{
    None,
    WalkOnly,
    RunOnly
}

public enum AnimationSource
{
    Database,
    Clip
}

namespace ModularAgentsRecorder
{

    public class MotionDataSampler : TrainingEventHandler
    {

        enum SamplerStates 
        {
            DontSample,
            Sample,
            WaitForAnim2Begin
        
        }

        private SamplerStates sampleMotionData = SamplerStates.DontSample;

      

        public Animator animator;
        public AnimationSource animationSource = AnimationSource.Clip;

        [SerializeField]
        MotionDataRecorder recorder;
        //public bool useMujocoNames = false;
        //public DataToSave dataToSave = DataToSave.qpos;


        #region animation-database

        [Header("Animation Database")]
        public string animationName = "anim";
        public EnvironmentConstraints environmentConstraint = EnvironmentConstraints.None;


        private bool _Run = false;
        private float _StartTime;
        private bool _IsDone = false;
        public bool IsDone
        {
            get
            {
                return _IsDone;
            }
        }
        private int AnimationCount = 0;
        private int _animationNumber = 0;
        private int _frameNumber = 0;
       // private float _fps = 0;

        #endregion



        #region animation-clip

        [Header("Animation Clip")]
        [SerializeField]
        MjBody PupetRoot;

     

        [Tooltip("This option will record from the beggining of the animation to the end, as checked from the phase of the animation. It can only be activated with a triggering event, typically a manual trigger to avoid the first frames based on a T pose")]
        public bool oneAnimationLoop = false;

        float last_phase_sampled = 0;


        public override EventHandler Handler => StartSampling;


        public Transform[] extraMujocoObjectsTracked;


        /*
        [SerializeField]
        MjDeepMimicObservations[] DMObs;

        [SerializeField]
        MjDeepMimicRewards[] DMRewards;
        

        [SerializeField]
        Transform FDkinematicRef;


        
        public bool check2LoadFromSPD = false;
        public SPDActuatorComponent spd;
        */


        #endregion

        IReadOnlyList<IMjJointState> pupetJointStates;


#if FD

      [Tooltip("if FDManager is not null, it will record poses and velocities based on FD Manager")]
      [SerializeField]
      MjFiniteDifferenceManager FDManager;
     

        IReadOnlyList<IMjJointState> FDJointStates;
    

        List<MjFiniteDifferenceJoint> jointsFD = null;
#endif

        List<MjBaseJoint> jointsPupet = null;
        

        public void OnApplicationQuit()
        {
            if (animationSource == AnimationSource.Database)
            {

                if (!_IsDone)
                {
                    FinalizeFactory();
                }

            }
        }

        private void OnEnable()
        {

      

        }

        private void Start()
        {
            UnityEngine.Random.InitState(0);  // same seed as Artanim synthetic-factory (SyntheticFactory.cs)

            //StartCoroutine(Init());  // async

            if (triggeringEvents.Count == 0)

            {
                sampleMotionData = SamplerStates.Sample;
                Debug.Log("Motion Data Sampler " + name + " has no triggering events, hence we start sampling motion data from the Start");

                if (oneAnimationLoop) { 
                    Debug.LogWarning("one AnimationLoop is set to true in Motion Data Sampler " + name + ", but it wont work since it has no triggering events, we will record as if oneAnimationLoop was set to false");
                    oneAnimationLoop = false;
                }

            }


            MjState.ExecuteAfterMjStart(GetJointOrderPupet);

#if FD
            //GetJointOrderFD();
            MjState.ExecuteAfterMjStart(GetJointOrderFD);

#endif


            if (!animator)
            {
                Debug.LogWarning("no animator to check phase");
                return;
            }
        }

//        public IEnumerator Init()
//        {
//            _Run = false;
//           // yield return StartCoroutine(SetAnimationController());
//            _Run = true;
//            _StartTime = Time.realtimeSinceStartup;
//        }

//        private IEnumerator SetAnimationController()
//        {
//            if (!animator)
//                animator = GetComponent<Animator>();



//            //Get an animation
//            // from Artanim synthetic-factory (SyntheticFactory.cs)

//            switch (animationSource)


//            {
//                case AnimationSource.Database:
//                    /*
//                    List<string> animationLabels = new List<string>() { "Animation" };
//                    if (environmentConstraint != EnvironmentConstraints.None)
//                    {
//                        if (environmentConstraint == EnvironmentConstraints.WalkOnly) animationLabels.Add("Animation_run");
//                        else if (environmentConstraint == EnvironmentConstraints.RunOnly) animationLabels.Add("Animation_walk");
//                    }
//                    var animationHandles = Addressables.LoadResourceLocationsAsync(animationLabels, Addressables.MergeMode.Intersection);
//                    while (!animationHandles.IsDone)
//                    {
//                        yield return null;
//                    }
//                    AnimationCount = animationHandles.Result.Count;
//                    Debug.Log($"Found {AnimationCount} animations in Addressables.");




//                    //Get an animation
//                    if (animationHandles.Result.Count > 0)
//                    {

//                        // iterate over all animations
//                        var animationLocation = animationHandles.Result[_animationNumber];



//#if UNITY_EDITOR
//                        // random animation a la synthetic-factory
//                        // var animationLocation = animationHandles.Result[UnityEngine.Random.Range(0, animationHandles.Result.Count)];
//                        var animatorHandle = Addressables.LoadAssetAsync<AnimatorController>(animationLocation);  // is a controller


//                        yield return animatorHandle;

//                        animator.runtimeAnimatorController = animatorHandle.Result;
//#endif

//                        animator.applyRootMotion = true;
//                        animator.enabled = true;
//                        animationName = animationLocation.PrimaryKey.Replace("Assets/Animations/", "");
//                        _frameNumber = 0;


//                        var CurrentClipInfo = animator.GetCurrentAnimatorClipInfo(0);
//                        _fps = CurrentClipInfo[0].clip.frameRate;

//                        _animationNumber++;
//                        recorder.fileName = animationName.Replace("/", "_").Replace("_Controller.controller", "");  // TODO: change ValueRecorder fileName from SerializeField to public
//                        Debug.Log($"animation clip n°{_animationNumber}: {animationName}");
//                    }
//                    else
//                        Debug.LogError("No animation controller component found in Addressables assets.");


//                    */
//                    break;
                    

//                case (AnimationSource.Clip):


//                    if (!animator)
//                        Debug.LogWarning("No animator component found. Will always return zero desired velocity.");
//                    if (animator && (!animator.applyRootMotion || !animator.hasRootMotion))
//                        Debug.LogWarning("Animator found, but no root motion in animator.");



//                    break;
//            }

//        }




        private void FinalizeFactory()
        {


            float duration = Time.realtimeSinceStartup - _StartTime;
            float perAnimationDuration = duration / (float)_animationNumber + 1;
            Debug.Log($"Duration = {duration}. Time per animation = {perAnimationDuration}");

            _Run = false;
            _animationNumber = 0;


#if UNITY_EDITOR
            EditorUtility.ClearProgressBar();
            EditorUtility.UnloadUnusedAssetsImmediate();
#endif


        }

        // float lastPhaseRecorded = -1;  // 


        private void StartSampling(object sender, EventArgs args)
        {
            if (oneAnimationLoop) { 
                sampleMotionData = SamplerStates.WaitForAnim2Begin;
                Debug.Log("Motion Data Sampler " + name + " was triggered, we wait for the animation to restart  at " + Time.fixedTimeAsDouble);
                return;

            }

            sampleMotionData = SamplerStates.Sample;
            Debug.Log("Motion Data Sampler " + name + " was triggered, we start sampling motion data at " + Time.fixedTimeAsDouble);

        }




        private void FixedUpdate()
        {
           


            CollectData();
            _frameNumber++;


        }


        int counti = 0;
        void CollectCounter()
        {
            recorder.Record(new double[] { counti }, "counter_");
            recorder.Record(new double[] { Time.fixedTimeAsDouble }, "time");

            counti++;
        }


        float AnimationPhase() {
            return animator.GetCurrentAnimatorStateInfo(0).normalizedTime % 1; 
        }

        void CollectPhase()
        {
            if (animator)
            {



                recorder.Record(new double[] { AnimationPhase() }, "phase");
            }




        }







        void CollectData()
        {

            if( sampleMotionData == SamplerStates.DontSample)
                { return; }


            if (sampleMotionData == SamplerStates.WaitForAnim2Begin)
            {
                float new_phase_sampled = AnimationPhase();
                if (new_phase_sampled < last_phase_sampled) //we are just starting an animation loop
                {
                    sampleMotionData = SamplerStates.Sample;
                    Debug.Log("The animation loop restarted, Motion Data Sampler " + name + " starts sampling motion data at " + Time.fixedTimeAsDouble);
                    last_phase_sampled = new_phase_sampled;
                    //we dont return, we already pick the first sample
                }
                else 
                {
                    last_phase_sampled = new_phase_sampled;
                    return;
                }


            }



            switch (animationSource)
            {
                case AnimationSource.Database:
                    if (_Run)
                    {
                        if (_animationNumber >= AnimationCount)
                        {
                            FinalizeFactory();
                            return;
                        }

#if UNITY_EDITOR
                        bool canceled = EditorUtility.DisplayCancelableProgressBar("Synthetic Factory", "Animation Generation Progress", _animationNumber / (float)AnimationCount);
                        if (canceled)
                        {
                            FinalizeFactory();
                            return;
                        }
#endif
                    }
                    break;

                case AnimationSource.Clip:

                    if (oneAnimationLoop )
                    {
                        float new_phase_sampled = AnimationPhase();
                        if (new_phase_sampled < last_phase_sampled)
                            { //we just finished an animation loop
                                sampleMotionData = SamplerStates.DontSample;
                                Debug.Log("The animation loop finished, Motion Data Sampler " + name + " stopts sampling motion data at " + Time.fixedTimeAsDouble);
#if UNITY_EDITOR
                                EditorApplication.ExitPlaymode();

#else
                                Application.Quit();
#endif
                                return; //we return to make sure we don't collect an extra sample before stoping
                        }
                        last_phase_sampled = new_phase_sampled;
                    }

                    break;

            }


            CollectCounter();
            CollectPhase();

            if (PupetRoot != null)
            {
                    CollectPositionsPupet("pos_");
                    CollectVelocitiesPupet("vel_");
                }


            if (FDManager != null)
            
                {
                    CollectPositionsFD("pos_");
                    CollectVelocitiesFD("vel_");

                }
            


        }


        
        //unsafe void CollectPositionsFD(object sender, EventArgs e)
        void CollectPositionsFD(string prefix = "")
        {

            if (jointsFD != null)
            {

                foreach (MjFiniteDifferenceJoint j in jointsFD)
                {


                    //if (useMujocoNames)
                    //    recorder.Record(j.QPos, prefix + j.PairedJoint.MujocoName);
                    //else
                        recorder.Record(j.QPos, prefix + j.name);

                }

            }

        }

       

        void CollectJointStates(string prefix = "")
        {

            if (pupetJointStates != null)
            {
                foreach (IMjJointState imj in pupetJointStates)
                {

                    recorder.Record(imj.Positions, prefix + "imjPupetPos_" + imj.Joint.name);
                    recorder.Record(imj.PositionErrors, prefix + "imjPupetPosErr_" + imj.Joint.name);
                    recorder.Record(imj.Velocities, prefix + "imjPupetVel_" + imj.Joint.name);

                }
            }

            if (FDJointStates != null)
            {
                foreach (IMjJointState imj in FDJointStates)
                {
                    recorder.Record(imj.Positions, prefix + "imjFDPos_" + imj.Name);
                    recorder.Record(imj.PositionErrors, prefix + "imjFDPosErr_" + imj.Name);
                    recorder.Record(imj.Velocities, prefix + "imjFDVel_" + imj.Name);


                }
            }

        }


        //unsafe void CollectPositionsPupet(object sender, EventArgs e)


        void CollectPositionsPupet(string prefix = "")
        {

            if (jointsPupet != null)
            {
                foreach (MjBaseJoint j in jointsPupet)
                {

                    //recorder.Record(j.GetQPos(), prefix + j.name);
                    recorder.Record(j.GetQPos(), prefix + j.name);
                    // recorder.Record(j.QPos, "FD_" + j.name);

                }
            }

        }


        //unsafe void CollectVelocitiesPupet(object sender, EventArgs e)

        void CollectVelocitiesPupet(string prefix = "")
        {

            if (jointsPupet != null)
            {
                foreach (MjBaseJoint j in jointsPupet)
                {
                    recorder.Record(j.GetQVel(), prefix + j.name);

                }
            }

        }


        void GetJointOrderPupet()
        {


            if (PupetRoot != null)
            {
                MjBaseJoint[] pupetJoints = PupetRoot.transform.GetComponentsInChildren<MjBaseJoint>();

                jointsPupet = pupetJoints.OrderBy(x => x.MujocoId).ToList();



            }

        }

#if FD

            // unsafe void CollectVelocitiesFD(object sender, EventArgs e)
            void CollectVelocitiesFD(string prefix = "")
        {


            foreach (MjFiniteDifferenceJoint j in jointsFD)
            {
                //if (useMujocoNames)
                //    recorder.Record(j.QVel, prefix +  j.PairedJoint.MujocoName);
                //else
                    recorder.Record(j.QVel, prefix + j.name);

            }


        }
        
     

        void GetJointOrderFD()
        {

            
            if (FDManager != null)
            {
                MjFiniteDifferenceJoint[] fdJoints = FDManager.transform.GetComponentsInChildren<MjFiniteDifferenceJoint>();

                jointsFD = fdJoints.OrderBy(x => x.PairedJoint.MujocoId).ToList();
            }
            //foreach(MjFiniteDifferenceJoint mjfd in jointsFD)
            //    Debug.Log("joints: " + mjfd.name + " mujocName: " + mjfd.PairedJoint.MujocoName + " " + mjfd.PairedJoint.MujocoId + " name: " + mjfd.PairedJoint.transform.name);

            

            //if (PupetRoot)
            //    GetJointOrderPupet();


        }
#endif
        /*
        private void LoadFromSPD()
        {
            check2LoadFromSPD = false;

            pupetJointStates = spd.ActiveReferenceStates.ToList(); //the states of the pupet joints


            Func<MjBaseJoint, IMjJointState> FindFDEquivalent = (MjBaseJoint joint) => IMjJointState.GetJointState(FDkinematicRef.GetComponentsInChildren<MjFiniteDifferenceJoint>().First(rj => joint.name.Contains(rj.name)).transform);


            FDJointStates = pupetJointStates.Select(js => FindFDEquivalent(js.Joint)).ToList();
        }
        */


    }


}