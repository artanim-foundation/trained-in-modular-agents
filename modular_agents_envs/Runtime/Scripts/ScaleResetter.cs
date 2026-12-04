using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScaleResetter : TrainingEventHandler
{
    [SerializeField]
    Transform root;

    public override EventHandler Handler => (_, _) => 
    {
        foreach(var t in root.GetComponentsInChildren<Transform>()) 
        {
            t.localScale = Vector3.one;
            print(t.name);
        }
    };
}
