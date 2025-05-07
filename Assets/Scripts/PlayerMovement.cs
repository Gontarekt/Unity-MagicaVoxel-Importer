using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private PlayerInput input;
    private InputAction moveAction;
    private Rigidbody rigidBody;
    public float moveSpeed = 1.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidBody  = GetComponent<Rigidbody>();
        input      = GetComponent<PlayerInput>();
        moveAction = input.actions["Move"];
    }

    // Update is called once per frame
    void Update()
    {
        //// ATTACK // Example of alternative method of Input handling
        
        //if (input.actions["Attack"].WasPressedThisFrame())
        //{
        //    Debug.Log("Attack Test");
        //}
        
        ////
    }

    void FixedUpdate()
    {
        //// MOVEMENT

        var moveDirection = moveAction.ReadValue<Vector3>();
        Vector3 move      = new Vector3(moveDirection.x, moveDirection.y, moveDirection.z);
        rigidBody.MovePosition(rigidBody.position + move * moveSpeed * Time.fixedDeltaTime);

        ////
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.phase == InputActionPhase.Performed)
        {
            Debug.Log("Attack Test Function Callback");
        }
    }
}
