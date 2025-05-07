using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private PlayerInput input;
    private InputAction moveAction;
    private Rigidbody rigidBody;

    public float moveSpeed    = 1.0f;
    public float turningSpeed = 500.0f;
    public float rollSpeed    = 100.0f;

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
        //// PLAYER TURNING

        Vector2 screenCenter     = new Vector2(Screen.width / 2f, Screen.height / 2f);
        Vector2 mousePos         = Input.mousePosition;
        Vector2 offsetFromCenter = mousePos - screenCenter;
        float yaw                = offsetFromCenter.x / Screen.width;
        float pitch              = -offsetFromCenter.y / Screen.height;

        transform.Rotate(Vector3.up * yaw * turningSpeed * Time.deltaTime, Space.World);
        transform.Rotate(Vector3.right * pitch * turningSpeed * Time.deltaTime, Space.Self);

        //// ROLLING

        var rollDirection = input.actions["Roll"].ReadValue<float>();
        transform.Rotate(transform.forward, rollDirection * rollSpeed * Time.deltaTime, Space.World);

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
