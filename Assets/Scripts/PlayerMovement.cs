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
    [SerializeField] private float ThrottlePercentagePerSecond = 50.0f;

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

        /// TURNING / STRAFING

        float yaw   = yawAction.ReadValue<float>();
        float pitch = pitchAction.ReadValue<float>();
        float roll  = rollAction.ReadValue<float>();

        if (yaw != 0) { Debug.Log("Yaw: " + yaw); }
        if (pitch != 0) { Debug.Log("Pitch: " + pitch); }
        if (roll != 0) { Debug.Log("Roll: " + roll); }

        if (input.actions["StrafeToggle"].ReadValue<float>() <= 0.0f)
        {
            if (yaw > 0) { FireThrusterGroup(ThrusterGroup.YawLeft); }
            else if (yaw < 0) { FireThrusterGroup(ThrusterGroup.YawRight); }
            if (pitch > 0) { FireThrusterGroup(ThrusterGroup.PitchUp); }
            else if (pitch < 0) { FireThrusterGroup(ThrusterGroup.PitchDown); }
            if (roll > 0) { FireThrusterGroup(ThrusterGroup.RollRight); }
            else if (roll < 0) { FireThrusterGroup(ThrusterGroup.RollLeft); }
        }
        else
        {
            if (yaw > 0) { FireThrusterGroup(ThrusterGroup.Left); }
            else if (yaw < 0) { FireThrusterGroup(ThrusterGroup.Right); }
            if (pitch > 0) { FireThrusterGroup(ThrusterGroup.Backward); }
            else if (pitch < 0) { FireThrusterGroup(ThrusterGroup.Forward); }
        }
        if (input.actions["StrafeUp"].ReadValue<float>() > 0.0f) { FireThrusterGroup(ThrusterGroup.Up); }
        if (input.actions["StrafeDown"].ReadValue<float>() > 0.0f) { FireThrusterGroup(ThrusterGroup.Down); }
    }

    void FireThrusterGroup(ThrusterGroup group, float percentagePower = 1.0f)
    {
        Debug.Log("Firing Thruster Group: " + group);

        foreach (var thruster in thrusters)
        {
            if ((thruster.Group & group) != 0) // Check it has the flag (doesn't have to be the ONLY flag enabled)
            {
                thruster.Fire(rigidBody, percentagePower);
            }
        }
    }
}
