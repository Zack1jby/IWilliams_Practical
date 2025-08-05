using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private string horizontalInputAxis = "Horizontal";
    [SerializeField] private string verticalInputAxis = "Vertical";
    [SerializeField] private float movementSpeed = 6f;
    [SerializeField] private float rotationSpeed = 10;
    private Vector3 movementDirection;
    private Rigidbody rigidBody;

    private void Awake()
    {
        rigidBody = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        float horizontalInput = Input.GetAxis(horizontalInputAxis);
        float verticalInput = Input.GetAxis(verticalInputAxis);
        Move(horizontalInput, verticalInput);
        Turning();
    }

    private void Move(float horizontal, float vertical)
    {
        movementDirection.Set(horizontal, 0, vertical);
        Vector3 movement = movementDirection.normalized * movementSpeed * Time.deltaTime;
        rigidBody.MovePosition(transform.position + movement);
    }

    private void Turning()
    {
        float mouseHorizontal = Input.mousePosition.x;
        float rotation = mouseHorizontal * rotationSpeed * Time.deltaTime;
        Quaternion newRotation = Quaternion.AngleAxis(rotation, Vector3.up);
        rigidBody.MoveRotation(newRotation);
    }
}
