using Unity.Cinemachine;
using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    [SerializeField] private GameObject m_player;
    [SerializeField] private GameObject m_cameras;
    [SerializeField] private GameObject m_gameHUD;
    [SerializeField] private GameObject m_audioManager;
    [SerializeField] private GameObject m_impulseManager;

    //reworking this eventually to point to scripts instead
    private const string m_fpsCameraPath = "VCAM-FPSView";
    private const string m_bowPath = "VCAM-FPSView/HandPivot/NewPlayerBow";
    private const string m_cameraAnchorPath = "CameraAnchor";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        //create and store the impulse manager
        GameObject impulseManager = Instantiate(m_impulseManager, Vector3.zero, Quaternion.identity);
        impulseManager.SetActive(true);

        //create and store the audio manager
        GameObject audioManager = Instantiate(m_audioManager, Vector3.zero, Quaternion.identity);
        audioManager.SetActive(true);

        //determine player start pos depending on game state
        Vector3 playerStartPos = transform.position;
        float startPan = transform.rotation.eulerAngles.y;

        if (Observer.GetInstance()?.GameState == GAME_STATE.SAVEDGAME)
        {
            //fetches the saved location and sets the player's position
            float x = PlayerPrefs.GetFloat("PlayerStartX");
            float y = PlayerPrefs.GetFloat("PlayerStartY");
            float z = PlayerPrefs.GetFloat("PlayerStartZ");
            playerStartPos = new Vector3(x, y, z);

            //sets start pan
            startPan = PlayerPrefs.GetFloat("PlayerPanAngle");
        }
        else
        {
            AudioManager.GetInstance()?.ChangePersistentBGM(SONG.OVERWORLD1);

            PlayerPrefs.DeleteKey("hasGrapple");
            PlayerPrefs.DeleteKey("PlayerStartX");
            PlayerPrefs.DeleteKey("PlayerStartY");
            PlayerPrefs.DeleteKey("PlayerStartZ");
            PlayerPrefs.DeleteKey("PlayerPanAngle");
            PlayerPrefs.DeleteKey("CheckpointIndex");

            Observer.GetInstance()?.SetGameState(GAME_STATE.SAVEDGAME);
        }

        //create and store the HUD
        GameObject gameHUD = Instantiate(m_gameHUD, Vector3.zero, Quaternion.identity);
        gameHUD.SetActive(true);

        //create and store the player at the proper start pos
        GameObject player = Instantiate(m_player, playerStartPos, Quaternion.identity);
        player.SetActive(true);

        //create and store the cameras
        GameObject cameras = Instantiate(m_cameras, Vector3.zero, Quaternion.identity);
        cameras.SetActive(true);

        //grab necessary transforms
        Transform fpsCamera = cameras.transform.Find(m_fpsCameraPath);
        Transform playerBow = cameras.transform.Find(m_bowPath);
        Transform playerCamAnchor = player.transform.Find(m_cameraAnchorPath);

        //set the camera's original rotation to match the spawner rotation
        CinemachinePanTilt cameraPanTiltComponent = fpsCamera.GetComponent<CinemachinePanTilt>();
        cameraPanTiltComponent.TiltAxis.Value = 0f;
        cameraPanTiltComponent.PanAxis.Value = startPan;

        //set player script references
        player.GetComponent<Player>().SetReferences(fpsCamera, playerBow);

        //set camera tracking target
        fpsCamera.gameObject.GetComponent<CinemachineCamera>().Target.TrackingTarget = playerCamAnchor;

        //die
        Destroy(this.gameObject);
    }
}
