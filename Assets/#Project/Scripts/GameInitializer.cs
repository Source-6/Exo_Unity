using Unity.VisualScripting;
using UnityEngine;

public class GameInitializer : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private PlayerControl playerControl;
    private Vector3 startingPlayerPos;
    [SerializeField] private CameraFollow cameraFollow;
    [SerializeField] private RoadManager roadManager;
    [SerializeField]private Transform road;

    void Start()
    {
        ObjectCreation();
        ObjectInitialisation();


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
