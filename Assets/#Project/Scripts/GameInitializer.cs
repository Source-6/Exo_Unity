using Unity.VisualScripting;
using UnityEngine;

public class GameInitializer : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private PlayerControl playerControl;
    [SerializeField] private CameraFollow cameraFollow;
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
    }

    private void ObjectInitialisation()
    {
        playerControl.Initialize();
        gameManager.Initialize(playerControl,cameraFollow);
        cameraFollow.Initialize(playerControl);
    }
}
