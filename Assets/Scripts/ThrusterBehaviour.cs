using UnityEngine;
using System;

[Flags] public enum ThrusterGroup
{ 
    Forward    = 0,
    Backward   = 1 << 0,
    Left       = 1 << 1,
    Right      = 1 << 2,
    Up         = 1 << 3,
    Down       = 1 << 4,
    RollLeft   = 1 << 5,
    RollRight  = 1 << 6,
    YawLeft    = 1 << 7,
    YawRight   = 1 << 8,
    PitchLeft  = 1 << 9,
    PitchRight = 1 << 10,
    ForwardEngines = 1 << 11
}


public class ThrusterBehaviour : MonoBehaviour
{
    public ThrusterGroup Group;
    public float ThrustForce = 3000;
    public bool isEngine     = false; // if true, thrust is controlled by Throttle

    // for percentage, use values between 0 and 1. 1 is 100%.
    public void Fire(Rigidbody target, float percentageThrustToUse = 1.0f)
    {
        Vector3 force = (-transform.forward) * (ThrustForce * percentageThrustToUse); // Forward direction of thruster is where thrust is expelled, force will be opposite direction.
        target.AddForceAtPosition(force, transform.position);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(transform.position, 0.1f);
        Gizmos.DrawLine(transform.position, transform.position + transform.forward);
    }
}
