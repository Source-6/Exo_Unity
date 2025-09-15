using UnityEngine;

public class GameManager : MonoBehaviour
{
    PlayerControl playerControl;
    CameraFollow cameraFollow;
    
    public void Initialize(PlayerControl playerControl, CameraFollow cameraFollow)
    {
        this.playerControl = playerControl;
        this.cameraFollow = cameraFollow;
    }

    void Update()
    {
        playerControl.Process();
        cameraFollow.Process(playerControl);
        
    }
}
