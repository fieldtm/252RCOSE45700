using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;
    private Vector3 movement;
    private float movementX, movementY;
    public float speed = 0;
    private Vector2 lookInput; // 마우스 입력 값을 저장할 변수
    private Vector3 rotate;
    private bool isGround;
    [Header("Jump")]
    public float jumpForce;

    [Header("Ground Check")]
    public float playerHeight;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent <Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        rotate += Vector3.up * lookInput.x;
        rb.MoveRotation(Quaternion.Euler(rotate));
    }

    private void FixedUpdate()
    {
        movement = transform.forward * movementY + transform.right * movementX;
        rb.MovePosition(transform.position + movement * speed * Time.deltaTime);
    }

    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
        movement = new Vector3 (movementX, 0.0f, movementY);
    }

    public void OnLook(InputValue value)
    {
        lookInput = value.Get<Vector2>() * 0.3f;
    }

    void OnJump()
    {
        isGround = Physics.Raycast(transform.position, Vector3.down, playerHeight * 0.5f + 0.2f);
        if(isGround)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }
}
