using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using Mujoco;

    [CustomEditor(typeof(LinkPupet))]
    public class LinkPupetEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();


        base.OnInspectorGUI();
        EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);

        GUILayout.Label("To Create Puppet for training environment:", EditorStyles.boldLabel);
        LinkPupet t = target as LinkPupet;


        if (GUILayout.Button("0.1. Align skeleton and Ragdoll MjBody"))
        {

            t.AlignRagdollMjBodyToRefSkeleton();
            EditorUtility.SetDirty(t);

        }

        if (GUILayout.Button("0.2. Remove joint position offsets"))
        {

            t.RemoveJointOffsets();
            EditorUtility.SetDirty(t);

        }




        GUILayout.Label("After aligning the MjBody positions (and the joints positions),\n please align the MjGeom without moving the joints and MjBody ");

        if (GUILayout.Button("1. Create Puppet"))
        {

            t.CreatePupetfromRagdoll();

        }

        EditorGUILayout.BeginHorizontal();

        t.Pupet_prefix = EditorGUILayout.TextField(new GUIContent("The Puppet Prefix", "The prefix that will appear in each MjBody forming the Puppet."), t.Pupet_prefix);
 
        t.PupetMaterial = (Material) EditorGUILayout.ObjectField( new GUIContent("The Puppet Material", "The material will be assigned to the geometry elements in the Puppet."), t.PupetMaterial, typeof(Material),false);
        EditorGUILayout.EndHorizontal();

      //  EditorGUILayout.BeginHorizontal();
      //  t.PupetRagdollRoot = (Transform) EditorGUILayout.ObjectField(new GUIContent("Puppet Root: ", "The root of the Puppet Ragdoll created."), t.PupetRagdollRoot, typeof(Transform), true);
      //  EditorGUILayout.EndHorizontal();


        if (GUILayout.Button("2. Loosen Pupet Joints"))
            {

                foreach (var h in t.PupetRagdollRoot.GetComponentsInChildren<MjHingeJoint>())
                {
                    h.Settings.Spring.Damping = 0;
                    h.Settings.Spring.Stiffness = 0;
                }

                foreach (var h in t.PupetRagdollRoot.GetComponentsInChildren<MjBallJoint>())
                {
                    h.Settings.Spring.Damping = 0;
                    h.Settings.Spring.Stiffness = 0;
                }

        }

        if (GUILayout.Button("3. Create & Weld MocapBodies"))
            {
                
                t.CreateMocapBodies();
            }


        EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);
        



        if (GUILayout.Button("Debug. Match Skeleton AND Ragdoll transforms"))
        {

            t.MatchRagdollMjBodyToRefSkeleton();
        }

        if(t.sT != null)
        { 
            int i = 0;
            foreach (var s in t.sT)
            {
                EditorGUILayout.BeginHorizontal();
                //EditorGUILayout.ObjectField(new GUIContent("Sk:", "skeleton transform."), s, typeof(Transform), false, GUILayout.ExpandWidth(true));
                EditorGUILayout.ObjectField( s, typeof(Transform), false, GUILayout.ExpandWidth(true));
                //EditorGUILayout.ObjectField(new GUIContent("Rg:", "ragdoll transform."), t.bT[i], typeof(Transform), false);

                if(i < t.bT.Length)
                    EditorGUILayout.ObjectField( t.bT[i], typeof(Transform), false);
                i++;
                if (GUILayout.Button("Al"))
                {

                    t.MatchPosition(s, t.bT[i]);
                }

                EditorGUILayout.EndHorizontal();


            }
        }

        serializedObject.ApplyModifiedProperties();

        }

      


    }
