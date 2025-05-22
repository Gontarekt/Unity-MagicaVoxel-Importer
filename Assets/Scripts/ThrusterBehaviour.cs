using UnityEngine;
using System;

[Flags] public enum ThrusterGroup
{ 
    None      = 0,
    Backward  = 1 << 0,
    Left      = 1 << 1,
    Right     = 1 << 2,
    Up        = 1 << 3,
    Down      = 1 << 4,
    RollLeft  = 1 << 5,
    RollRight = 1 << 6,
    YawLeft   = 1 << 7,
    YawRight  = 1 << 8,
    PitchDown = 1 << 9,
    PitchUp   = 1 << 10,
    ForwardEngines = 1 << 11,
    Forward   = 1 << 12
}


public class ThrusterBehaviour : MonoBehaviour
{
    [SerializeField] public ThrusterGroup Group;
    [SerializeField] private float ThrustForce = 3000;
    [SerializeField] private bool isEngine     = false; // if true, thrust is controlled by Throttle
    [SerializeField] private float ParticleStopDelay = 0.1f; // How long after firing stops/last checked to stop emission
    private float stopTimer = 0.0f;

    private void Update()
    {
        /// STOP PARTICLE EMISSION AFTER DELAY

        stopTimer += Time.deltaTime;
        if (stopTimer >= ParticleStopDelay)
        {
            ParticleSystem particles = GetComponent<ParticleSystem>();
            particles.Stop();
        }
    }

    // for percentage, use values between 0 and 1. 1 is 100%.
    public void Fire(Rigidbody target, float percentageThrustToUse = 1.0f)
    {
        //Debug.Log("Firing Thruster of Group: " + Group);

        /// THRUST

        Vector3 force = (-transform.forward) * (ThrustForce * percentageThrustToUse); // Forward direction of thruster is where thrust is expelled, force will be opposite direction.
        target.AddForceAtPosition(force, transform.position);

        /// THRUST PARTICLES

        ParticleSystem particles = GetComponent<ParticleSystem>();
        if (!particles.isPlaying)
        {
            particles.Play();
        }
        stopTimer = 0.0f;    
    }

    void OnDrawGizmos()
    {
        Gizmos.color = isEngine ? Color.magenta : Color.red;
        Gizmos.DrawSphere(transform.position, 0.1f);
        Gizmos.DrawLine(transform.position, transform.position + transform.forward);
    }
}
