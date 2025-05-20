using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using Unity.Hierarchy;
using System.Collections.Generic;
using Unity.VisualScripting;

public class PlayerMovement : MonoBehaviour
{
    private PlayerInput input;
    private Rigidbody rigidBody;
    private InputAction yawAction;
    private InputAction pitchAction;
    private InputAction rollAction;
    private InputAction throttleAction;

    private List<ThrusterBehaviour> thrusters = new();
    private float throttle = 0.0f; /// Increases and decreases what percentage of the main engines output will be used 
    public float ThrottlePercentagePerSecond = 50.0f;

    bool holdingStrafeKey = false; // Determines whether movement keys will turn or strafe the ship, Shouldn't do both
    //bool strafingLeft     = false;
    //bool strafingRight    = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidBody      = GetComponent<Rigidbody>();
        input          = GetComponent<PlayerInput>();
        yawAction      = input.actions["Yaw"];
        pitchAction    = input.actions["Pitch"];
        rollAction     = input.actions["Roll"];
        throttleAction = input.actions["Throttle"];
        thrusters.AddRange(GetComponentsInChildren<ThrusterBehaviour>());
    }

    void OnDrawGizmos()
    {
        if (TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            rigidBody = rb;
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(rigidBody.worldCenterOfMass, 0.5f);
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    void FixedUpdate()
    {
        /// THROTTLE ~ Fire Forward Engines

        float throttleInputValue = throttleAction.ReadValue<float>();
        throttle += throttleInputValue * Time.deltaTime * ThrottlePercentagePerSecond;
        if (throttle < 0) { throttle = 0; }
        else if (throttle > 100.0f) { throttle = 100.0f; }
        // DEBUG
        if (throttle > 0) {
            FireThrusterGroup(ThrusterGroup.ForwardEngines, (throttle / 100.0f));

            Debug.Log("Thottle: " + throttle); 
        }

        /// TURNING

        float yaw   = yawAction.ReadValue<float>();
        float pitch = pitchAction.ReadValue<float>();
        float roll  = rollAction.ReadValue<float>();

        if (yaw != 0) { Debug.Log("Yaw: " + yaw); }
        if (pitch != 0) { Debug.Log("Pitch: " + pitch); }
        if (roll != 0) { Debug.Log("Roll: " + roll); }

        /// 
    }

    void FireThrusterGroup(ThrusterGroup group, float percentagePower = 1.0f)
    {
        foreach (var thruster in thrusters)
        {
            if (thruster.Group == group)
            {
                thruster.Fire(rigidBody, percentagePower);
            }
        }
    }

    public void OnStrafeLeft(InputAction.CallbackContext context)
    {
        Debug.Log("TestStrafeLeft");
    }
}
