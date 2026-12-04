using Mujoco;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AdjustWelds : MonoBehaviour
{



    public Transform weldsParent;

    public SolverImpedance SolverImpedanceSettings = SolverImpedance.Default;
    public SolverReference SolverReferenceSettings = SolverReference.Default;


    MjWeld[] welds;


    

    public void UpdateValues()
    {
        if (!weldsParent)
            weldsParent = transform; 
       
        welds = weldsParent.GetComponentsInChildren<MjWeld>();
        foreach (var weld in welds)
        {
            weld.SolverImpedanceSettings = SolverImpedanceSettings;
            weld.SolverReferenceSettings = SolverReferenceSettings;


        }
    
    
    }


}
