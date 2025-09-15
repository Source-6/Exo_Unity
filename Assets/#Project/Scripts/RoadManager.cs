using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(Collider))]
public class RoadManager : MonoBehaviour
{

    public float roadLength;
    public float roadWidth;
    // public Transform transform;
    public void Initialize()
    {
        roadLength = transform.localScale.z * 10;
        roadWidth = transform.localScale.x * 10;
        transform.position = new Vector3();
    }
}
