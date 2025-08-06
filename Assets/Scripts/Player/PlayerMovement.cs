using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private string horizontalInputAxis = "Horizontal";
    [SerializeField] private string verticalInputAxis = "Vertical";
    [SerializeField] private string mouseInputAxis = "Mouse X";
    [SerializeField] private float movementSpeed = 6f;
    [SerializeField] private float rotationSpeed = 180f;
    private Vector3 direction;

    private void Awake()
    {
        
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
        direction.Set(horizontal, 0, vertical);
        Vector3 movement = direction.normalized * movementSpeed * Time.deltaTime;
        transform.Translate(movement);
    }

    private void Turning()
    {
        float mouseHorizontal = Input.GetAxis(mouseInputAxis);
        float rotation = mouseHorizontal * rotationSpeed * Time.deltaTime;
        transform.Rotate(Vector3.up, rotation);
    }
}
