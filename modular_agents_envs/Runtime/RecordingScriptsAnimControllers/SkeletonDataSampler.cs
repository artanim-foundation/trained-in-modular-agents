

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


using ModularAgents.MotorControl;
using System;
using System.IO;




namespace ModularAgentsRecorder
{

    public class SkeletonDataSampler : TrainingEventHandler
    {

        enum SamplerStates 
        {
            DontSample,
            Sample,
            WaitForAnim2Begin
        
        }

        private SamplerStates sampleMotionData = SamplerStates.DontSample;

      

        public Animator animator;
        

        [SerializeField]
        MotionDataRecorder recorder;
       

        private int _frameNumber = 0;



        #region animation-clip

        //[Header("Animation Clip")]
        [SerializeField]
        Transform skeletonRoot;

        [SerializeField]
        Avatar skeletonAvatar;

        public
        string prefix4Bones = "REF";

        public 
        Transform[] skeletonTransforms;

        public 
        string[] skeletonNames;
        //public bool useNamesFromAvatarDef;


        [Tooltip("This option will record from the beggining of the animation to the end, as checked from the phase of the animation. It can only be activated with a triggering event, typically a manual trigger to avoid the first frames based on a T pose")]
        public bool oneAnimationLoop = false;

        float last_phase_sampled = 0;


        public override EventHandler Handler => StartSampling;



        #endregion

        IReadOnlyList<IMjJointState> pupetJointStates;



        public void OnApplicationQuit()
        {
           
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
                Debug.Log("Skeleton Data Sampler " + name + " has no triggering events, hence we start sampling motion data from the Start");

                if (oneAnimationLoop) { 
                    Debug.LogWarning("one AnimationLoop is set to true in Motion Data Sampler " + name + ", but it wont work since it has no triggering events, we will record as if oneAnimationLoop was set to false");
                    oneAnimationLoop = false;
                }

            }



            if (!animator)
            {
                Debug.LogWarning("no animator to check phase");
                return;
            }

            PrepareSkeleton4Recording();

        }



        void PrepareSkeleton4Recording()
        {

            Transform[] skeletonCandidates = skeletonRoot.GetComponentsInChildren<Transform>();


            List<string> skeletonNamesInHumanoidHierarchy =  new List<string>();
            List<Transform> skeletonTransformsInHumanoidDefinition = new List<Transform>();


            foreach (Transform b in skeletonCandidates)
            {


                string humanName = skeletonAvatar.humanDescription.human.FirstOrDefault(hb => hb.boneName == b.name).humanName;
                Debug.Log("for candidate " + b.name + " I found " + humanName);
                // if (humanName.Length > 0)
                if (humanName != null)
                { 
                
                    skeletonNamesInHumanoidHierarchy.Add(humanName);
                    skeletonTransformsInHumanoidDefinition.Add( b);
                
                }

            }

            skeletonNames = skeletonNamesInHumanoidHierarchy.ToArray();
            skeletonTransforms = skeletonTransformsInHumanoidDefinition.ToArray();

        }


       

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




                    if (oneAnimationLoop )
                    {
                        float new_phase_sampled = AnimationPhase();
                        if (new_phase_sampled < last_phase_sampled)
                            { //we just finished an animation loop
                                sampleMotionData = SamplerStates.DontSample;
                                Debug.Log("The animation loop finihsed, Motion Data Sampler " + name + " stopts sampling motion data at " + Time.fixedTimeAsDouble);
#if UNITY_EDITOR
                                EditorApplication.ExitPlaymode();

#else
                                Application.Quit();
#endif
                                return; //we return to make sure we don't collect an extra sample before stoping
                        }
                        last_phase_sampled = new_phase_sampled;
                    }

        

            CollectCounter();
            CollectPhase();


            CollectSkeletonData(prefix4Bones);



        }


      

       
        /*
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

            
        }
        */




        void CollectSkeletonData(string prefix = "")
        {

            if (skeletonTransforms != null)
            {
                for (int i = 0; i < skeletonTransforms.Length; i++) 

                {

                    recorder.Record(skeletonTransforms[i].position, prefix + "_pos_" +  skeletonNames[i]);
                    recorder.Record(skeletonTransforms[i].rotation, prefix +  "_rot_" + skeletonNames[i]);



                }
            }

        }







    }


}