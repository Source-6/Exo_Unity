// using System.Collections;
// using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine;
using UnityEditor.Callbacks;
using UnityEngine.Rendering;


[RequireComponent(typeof(Rigidbody))]

public class PlayerControl : MonoBehaviour
{


    public InputActionAsset actions;
    public float speed = 1f;
    [SerializeField] float jumpIntensity = 5f;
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

    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            isGrounded = true;
        }
    }

    public void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            //dont worry
        }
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
        //an unsuccesful attempt to change de spawn position of the cube (4h spent on this)

    }

    private void MoveX()  //left right
    {
        float xMove = xAxis.ReadValue<float>();
        Vector3 mouvementX = speed * Time.deltaTime * xMove * transform.right;
        rigidbody.MovePosition(rigidbody.position + mouvementX);
    }

    private void MoveZ()    //make the cube move forward (no inputs)
    {
        Vector3 mouvementZ = speed * Time.deltaTime * transform.forward;
        rigidbody.MovePosition(rigidbody.position + mouvementZ);

    }

    private void Jump()   //(trying to) make the cube jump
    {

        float yMove = yAxis.ReadValue<float>();
        // transform.position += intensity * Time.deltaTime * yMove * transform.up;

        //transform.position += jumpIntensity * Time.deltaTime * yMove * transform.up;
        rigidbody.AddForce(Vector3.up * jumpIntensity, ForceMode.Impulse);
        isGrounded = false;
        Debug.Log($"grounded : {isGrounded}, ymove {yMove}");

        // Debug.Log($"intensity : {intensity}, yMove : {yMove}, tranform.up : {transform.up}, transform.position : {transform.position}");

        // Debug.Log($"saut {yMove}");






    }

}
