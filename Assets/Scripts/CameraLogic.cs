using UnityEngine;

public class CameraLogic : MonoBehaviour
{
    public Transform Player;
    public Transform ViewPoint;
    public Transform AIMViewPoint;
    public float RotationSpeed = 5f;
    public GameObject TPSCamera;
    public GameObject AIMCamera;

    private bool TPSMode = true;
    private bool AIMMode = false;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        SwitchCameraMode(true, false); // mulai dari TPS Mode
    }

    void Update()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        // arah kamera utama (TPS)
        Vector3 viewDir = Player.position - new Vector3(transform.position.x, Player.position.y, transform.position.z);
        ViewPoint.forward = viewDir.normalized;

        // arah input gerakan (WASD)
        Vector3 inputDir = ViewPoint.forward * verticalInput + ViewPoint.right * horizontalInput;

        if (inputDir != Vector3.zero)
        {
            Player.forward = Vector3.Slerp(Player.forward, inputDir.normalized, Time.deltaTime * RotationSpeed);
        }
        else if (AIMMode) // saat mode tasbih
        {
            Vector3 dirToAim = AIMViewPoint.position - new Vector3(transform.position.x, AIMViewPoint.position.y, transform.position.z);
            AIMViewPoint.forward = dirToAim.normalized;

            Player.forward = Vector3.Slerp(Player.forward, dirToAim.normalized, Time.deltaTime * RotationSpeed);
        }
    }

    public void CameraModeChanger(bool TPS, bool AIM)
    {
        SwitchCameraMode(TPS, AIM);
    }

    private void SwitchCameraMode(bool TPS, bool AIM)
    {
        TPSMode = TPS;
        AIMMode = AIM;

        TPSCamera.SetActive(TPS);
        AIMCamera.SetActive(AIM);
    }
}
