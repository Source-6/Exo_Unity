using Unity.VisualScripting;
using UnityEngine;

public class GameInitializer : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private PlayerControl playerControl;
    [SerializeField] private Vector3 startingPlayerPos;
    [SerializeField] private CameraFollow cameraFollow;
    [SerializeField] private RoadManager roadManager;
    [SerializeField]private Transform road;
    // private roadLenght = RoadManager.roadLenght;

    void Start()
    {
        ObjectCreation();
        ObjectInitialisation();

        road.position = new Vector3();
        startingPlayerPos = new Vector3(road.position.x, road.position.y + 100, 0 - (200 / 2));
        Debug.Log($"pos x {road.position.x},pos y {road.position.y},pos z {road.position.z}");
        Debug.Log(startingPlayerPos);
    }

    private void ObjectCreation()
    {
        playerControl = Instantiate(playerControl);
        gameManager = Instantiate(gameManager);
        cameraFollow = Instantiate(cameraFollow);
        roadManager = Instantiate(roadManager);
    }

    private void ObjectInitialisation()
    {
        playerControl.Initialize(startingPlayerPos);
        gameManager.Initialize(playerControl, cameraFollow);
        cameraFollow.Initialize(playerControl);
        roadManager.Initialize();
    }
}
