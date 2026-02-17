using UnityEngine;

public class Camera : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Transform cameraPosition;
    void Update()
    {
        transform.position = GetComponent<UnityEngine.Camera>().transform.position; //sets camera position to player
    }
}
