using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;


[CustomEditor(typeof(AdjustWelds))]
public class AdjustWeldsEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        base.OnInspectorGUI();

        AdjustWelds t = target as AdjustWelds;

        if (GUILayout.Button("Apply values"))
            t.UpdateValues();

        

    }
}
