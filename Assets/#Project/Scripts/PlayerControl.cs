// using System.Collections;
// using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine;
using UnityEditor.Callbacks;


[RequireComponent(typeof(Rigidbody))]

public class PlayerControl : MonoBehaviour
{


    public InputActionAsset actions;
    public float speed = 1f;
    [SerializeField] float jumpIntensity = 1f;
    [SerializeField] float jumpHeigth = 20f;
    private InputAction xAxis;
    private InputAction yAxis;
    private Rigidbody rigidbody;
    private Vector3 startingPos;
    private bool isGrounded;

    public void Initialize(Vector3 startingPos)
    {
        xAxis = actions.FindActionMap("CubeActionsMap").FindAction("XAxis");
        yAxis = actions.FindActionMap("CubeActionsMap").FindAction("YAxis");
        isGrounded = true;
        rigidbody = GetComponent<Rigidbody>();
        this.startingPos = startingPos;
        SetPosition(startingPos);
        MoveX();
        MoveZ();
        Jump();
    }

    public void Process()
    {
        MoveX();
        MoveZ();
        Jump();
    }

    void OnEnable()
    {
        actions.FindActionMap("CubeActionsMap").Enable();
    }

    void OnDisable()
    {
        actions.FindActionMap("CubeActionsMap").Disable();
    }


    private void SetPosition(Vector3 position)
    {
        rigidbody.MovePosition(position);
    }

    private void MoveX()  //left right
    {
        float xMove = xAxis.ReadValue<float>();
        transform.position += speed * Time.deltaTime * xMove * transform.right;
    }

    private void MoveZ()    //make the cube move forward (no inputs)
    {
        transform.position += speed * Time.deltaTime * transform.forward;

    }

    private void Jump()   //(trying to) make the cube jump
    {

        float yMove = yAxis.ReadValue<float>();
        // transform.position += intensity * Time.deltaTime * yMove * transform.up;

        transform.position += jumpIntensity * Time.deltaTime * yMove * transform.up;
        isGrounded = false;

        // Debug.Log($"intensity : {intensity}, yMove : {yMove}, tranform.up : {transform.up}, transform.position : {transform.position}");

        // Debug.Log($"saut {yMove}");






    }

}
