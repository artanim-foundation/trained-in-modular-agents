using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using Mujoco;


using ModularAgents.Kinematic.Mujoco;

    [CustomEditor(typeof(LinkFD))]
    public class LinkFDEditor : Editor
    {



        public override void OnInspectorGUI()
        {
            serializedObject.Update();


        base.OnInspectorGUI();
        EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);

        GUILayout.Label("To Create FD components: ", EditorStyles.boldLabel);


        GUILayout.Label("0. Make sure the skeleton and the ragdoll face the same direction ");

        LinkFD t = target as LinkFD;

        if (GUILayout.Button("1. Connect roots"))
        {

            t.AddFDManagerAndFirstFDJoint();
            

        }



        if (GUILayout.Button("2. Align FDBody and MjBody"))
        {

            t.AlignMjBodyToFDSkeleton();
            EditorUtility.SetDirty(t);

        }


        if (GUILayout.Button("3. Link FD Components"))
        {

            t.AddFiniteDifferenceManagerBodiesAndJoints();

        }
        GUILayout.Label("TODO: remove error when creating FD elements that are not yet linked ", EditorStyles.boldLabel);


        /*
      EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);

      GUILayout.Label("To Debug MjBodyAlignment: ", EditorStyles.boldLabel);
      EditorGUILayout.BeginHorizontal();




      if (GUILayout.Button("Test"))
      {

          t.Align1MjBodyToFDSkeleton(t.tempSelection);

      }

        EditorGUILayout.EndHorizontal();*/






        serializedObject.ApplyModifiedProperties();

        }

      


    }
