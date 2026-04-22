using UnityEngine;

public class PlayerController : MonoBehaviour
{
   [Header("Movement")]
   public float moveSpeed = 5f;
   public float sprintSpeed = 8f;

   [Header("Mouse Look")]
   public float mouseSensitivity = 2f;
   public Transform cameraTransform;

   private CharacterController characterController;
   private float verticalRotation = 0f;
   private float verticalVelocity = 0f;
   private float gravity = -9.91f;

   private void Awake()

   {
    characterController = GetComponent<CharacterController>();
    //Lock and hide cursor
    Cursor.lockState = CursorLockMode.Locked;
    Cursor.visible = false;
   }
   private void Update()
   {
    HandleMovement();
    HandleMouseLook();
   }
   private void HandleMovement()
   {
    //Get input axes
    float horizontal = Input.GetAxis("Horizontal");
    float vertical = Input.GetAxis("Vertical");
     //Sprint when holding left shift
     float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : moveSpeed;
      
       //Calculate movement direction relative to player facing direction
      Vector3 move = transform.right * horizontal + transform.forward * vertical;
      move = move.normalized * currentSpeed;

      //Apply gravity
      if (characterController.isGrounded)
      {
        verticalVelocity = -1f;
      }
      else 
      {
        verticalVelocity += gravity * Time.deltaTime;
      }
      move.y = verticalVelocity;
      //Apply movement
      characterController.Move(move * Time.deltaTime);
   }
   private void HandleMouseLook()
   {
    //Get mouse input
    float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
    float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

    //Rotate player left and right
    transform.Rotate(0, mouseX, 0);

    //Rotate camera up and down, clamped to prevent over roation

    verticalRotation -= mouseY;
    verticalRotation = Mathf.Clamp(verticalRotation, -80f, 80f);
    cameraTransform.localRotation = Quaternion.Euler(verticalRotation, 0, 0);
   }

}