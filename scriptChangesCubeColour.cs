using UnityEngine;
using UnityEngine.InputSystem;
public class ScriptChangesCubeColour : MonoBehaviour
{
    public InputAction redAction;
    public InputAction blueAction;
    public InputAction greenAction;
    
    private Renderer _cubeRenderer;
    private void OnEnable()
    {
        redAction.Enable();
        blueAction.Enable();
        greenAction.Enable();
    }

    void OnDisable()
    {
        redAction.Disable();
        blueAction.Disable();
        greenAction.Disable();
    }
    private void Start()
    {
        _cubeRenderer = GetComponent<Renderer>();
    }
    void Update()
    {
        
        if (redAction.WasPerformedThisFrame())
        {
            _cubeRenderer.material.color = Color.red;
        }

        if (redAction.WasPerformedThisFrame())
        {
            _cubeRenderer.material.color = Color.green;
        }
        
        if (blueAction.WasPerformedThisFrame())
        {
            _cubeRenderer.material.color = Color.blue;
        }
    }
}
