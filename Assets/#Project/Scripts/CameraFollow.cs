using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private int gapWithCube;
    [SerializeField] private int height;
    PlayerControl playerControl;
    Vector3 cVector;

    public void Initialize(PlayerControl playerControl)
    {
        this.playerControl = playerControl;

    }

    public void Process(PlayerControl playerControl)
    {
        cVector = playerControl.transform.position - (Vector3.forward * gapWithCube)+(Vector3.up * height);
        cVector.x = 0;
        transform.position = cVector;

    }


}
