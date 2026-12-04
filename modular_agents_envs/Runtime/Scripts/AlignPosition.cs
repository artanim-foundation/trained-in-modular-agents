using UnityEngine;



#if UNITY_EDITOR

using UnityEditor;

[CustomEditor(typeof(AlignPosition))]
public class AlignPositionEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();


        base.OnInspectorGUI();


        GUILayout.Label("To Create Puppet for training environment:", EditorStyles.boldLabel);
        AlignPosition t = target as AlignPosition;


        if (GUILayout.Button("1. Place destinations where source is"))
        {

            t.AlignBodies();
            EditorUtility.SetDirty(t);

        }



    }

}









#endif

public class AlignPosition : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public Transform source;

    public Transform[] destinations;


        public void AlignBodies()
        { 
        
            foreach (Transform t in destinations) 
                t.position = source.position;
        
        
        }

   
}
