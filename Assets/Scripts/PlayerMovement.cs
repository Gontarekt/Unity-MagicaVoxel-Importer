using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    private PlayerInput input;
    private InputAction moveAction;
    private Rigidbody rigidBody;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidBody  = GetComponent<Rigidbody>();
        input      = GetComponent<PlayerInput>();
        moveAction = input.actions["Move"];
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
        //// PLAYER TURNING

        

        //// ROLLING

        

        ////
    }

    void FixedUpdate()
    {
        //// MOVEMENT

        

        ////
    }
}
