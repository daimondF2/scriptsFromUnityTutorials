using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float moveSpeed; // set move speed
    public Transform orientation; //connect to orientation

    private float _horizontalInput;
    private float _verticalInput;
    
    Vector3 _moveDirection;
    private Rigidbody _rb; //reference rigid body
    private void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _rb.freezeRotation = true; // so player doesnt fall lol
    }
    private void Update()
    {
        MyInput();
    }

    private void FixedUpdate()
    {
        MovePlayer();
    }

    private void MyInput()
    {
         _horizontalInput = Input.GetAxisRaw("Horizontal");
         _verticalInput = Input.GetAxisRaw("Vertical");
    }

    private void MovePlayer()
    {
        //calculates movement direction
        _moveDirection = orientation.forward * _verticalInput + orientation.right * _horizontalInput;
        _rb.AddForce(_moveDirection.normalized * moveSpeed * 10f, ForceMode.Force);
    }

}
