using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine;

public class PlayerControl : MonoBehaviour
{

    //public InputActions actions;

    public InputActionAsset actions;
    public float speed = 1f;
    public float intensity = 1f;
    private InputAction xAxis;
    private InputAction yAxis;

    public void Initialize()
    {
        xAxis = actions.FindActionMap("CubeActionsMap").FindAction("XAxis");
        yAxis = actions.FindActionMap("CubeActionsMap").FindAction("YAxis");
        MoveX();
        MoveZ();
        MoveY();
    }

    public void Process()
    {
        MoveX();
        MoveZ();
        MoveY();
    }

    void OnEnable()
    {
        actions.FindActionMap("CubeActionsMap").Enable();

    }

    void OnDisable()
    {
        actions.FindActionMap("CubeActionsMap").Disable();
    }


    private void MoveX()
    {
        float xMove = xAxis.ReadValue<float>();
        transform.position += speed * Time.deltaTime * xMove * transform.right;
        Debug.Log(xMove);

    }

    private void MoveZ()    //make the cube move forward (no inputs)
    {
        transform.position += speed * Time.deltaTime * transform.forward;

    }

    private void MoveY()
    {
        float yMove = yAxis.ReadValue<float>();
        transform.position += intensity * Time.deltaTime * yMove * transform.up;
        Debug.Log("saut");
    }

}
