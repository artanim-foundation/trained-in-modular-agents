using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class ControllerManager : MonoBehaviour
{
    public static ControllerManager Instance;

    private InputDevice leftController;
    private InputDevice rightController;

    private void Awake()
    {
        Instance = this;
        InitializeDevices();
    }

    /// <summary>
    /// Retrieves the left and right hand controllers.
    /// </summary>
    private void InitializeDevices()
    {
        // Get left-hand controller
        List<InputDevice> devices = new List<InputDevice>();
        InputDevices.GetDevicesAtXRNode(XRNode.LeftHand, devices);
        if (devices.Count > 0)
        {
            leftController = devices[0];
        }
        else
        {
            //Debug.LogWarning("Left controller not found.");
        }

        // Get right-hand controller
        devices.Clear();
        InputDevices.GetDevicesAtXRNode(XRNode.RightHand, devices);
        if (devices.Count > 0)
        {
            rightController = devices[0];
        }
        else
        {
           // Debug.LogWarning("Right controller not found.");
        }
    }

    /// <summary>
    /// Re-acquire controllers if they become invalid (for example, after a disconnect).
    /// </summary>
    private void Update()
    {
        if (!leftController.isValid || !rightController.isValid)
        {
            InitializeDevices();
        }
    }

    /// <summary>
    /// Returns true if the left controller’s primary button is pressed.
    /// For many controllers (e.g. Oculus), this is the “X” button.
    /// </summary>
    public bool leftPrimaryButtonDown()
    {
        if (leftController.isValid)
        {
            bool pressed = false;
            if (leftController.TryGetFeatureValue(CommonUsages.primaryButton, out pressed))
            {
                return pressed;
            }
        }
        return false;
    }

    /// <summary>
    /// Returns true if the left controller’s secondary button is pressed.
    /// For many controllers (e.g. Oculus), this is the “Y” button.
    /// </summary>
    public bool leftSecondaryButtonDown()
    {
        if (leftController.isValid)
        {
            bool pressed = false;
            if (leftController.TryGetFeatureValue(CommonUsages.secondaryButton, out pressed))
            {
                return pressed;
            }
        }
        return false;
    }

    /// <summary>
    /// Returns true if the right controller’s primary button is pressed.
    /// For many controllers (e.g. Oculus), this is the “A” button.
    /// </summary>
    public bool rightPrimaryButtonDown()
    {
        if (rightController.isValid)
        {
            bool pressed = false;
            if (rightController.TryGetFeatureValue(CommonUsages.primaryButton, out pressed))
            {
                return pressed;
            }
        }
        return false;
    }

    /// <summary>
    /// Returns true if the right controller’s secondary button is pressed.
    /// For many controllers (e.g. Oculus), this is the “B” button.
    /// </summary>
    public bool rightSecondaryButtonDown()
    {
        if (rightController.isValid)
        {
            bool pressed = false;
            if (rightController.TryGetFeatureValue(CommonUsages.secondaryButton, out pressed))
            {
                return pressed;
            }
        }
        return false;
    }
}
