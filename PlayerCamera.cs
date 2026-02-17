using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    public float sensX; //set sens (using inspection)
    public float sensY;

    public Transform orientation;
    
    private float _xRotation;
    private float _yRotation;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked; //locks camera to player
        Cursor.visible = false;
    }
    // Update is called once per frame
    private void Update() 
    {
        //get mouse input
        float mouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * sensX;
        float mouseY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * sensY;

        _yRotation += mouseX;
        
        _xRotation -= mouseY;
        _xRotation = Mathf.Clamp(_xRotation, -90f, 90f); //locks look up down 90 degrees
        
        //rotate cam + orientation
        transform.rotation =  Quaternion.Euler(_xRotation, _yRotation, 0);
        orientation.rotation = Quaternion.Euler(0, _yRotation, 0);


    }
}
