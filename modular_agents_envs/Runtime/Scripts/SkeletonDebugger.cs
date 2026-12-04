using System.Collections;
using System.Collections.Generic;
//using Unity.Barracuda;
using UnityEngine;

public class SkeletonDebugger : MonoBehaviour
{
    public bool generateSphere = false;
    public bool hideMeshes = false;
    public float scale = 0.05f;
    public Transform root;

    public LayerMask spheresLayer;

    bool sphereAdded = false;
    bool meshHidden = false;

    void Update()
    {
        if (generateSphere && !sphereAdded)
        {
            GenerateSkeleton(root);
            sphereAdded = true; // Prevents re-generation in the next frame
        }

        if (hideMeshes != meshHidden)
        {
            var mrs = root.GetComponentsInChildren<MeshRenderer>();

            foreach(var mr in mrs) mr.enabled = !hideMeshes;

            var smrs = root.GetComponentsInChildren<SkinnedMeshRenderer>();

            foreach (var mr in smrs) mr.enabled = !hideMeshes;

            meshHidden = hideMeshes;
        }
    }

    void GenerateSkeleton(Transform current)
    {
        if (current == null) return;

        // Create a sphere at the current joint
        GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        sphere.transform.localScale = new Vector3(scale, scale, scale);
        sphere.layer = spheresLayer;

        // Iterate through all children of the current transform
        foreach (Transform child in current)
        {
            GenerateSkeleton(child); // Recursively generate for each child
        }

        sphere.transform.parent = current;
        sphere.transform.localPosition = Vector3.zero;   

    }
}
