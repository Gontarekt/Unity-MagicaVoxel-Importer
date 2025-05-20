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
    PitchRight = 1 << 10
}


public class ThrusterBehaviour : MonoBehaviour
{
    public ThrusterGroup Group;
    public float ThrustForce = 3000;

    public void Fire(Rigidbody target)
    {
         
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(transform.position, 0.1f);
        Gizmos.DrawLine(transform.position, transform.position + transform.forward);
    }
}
