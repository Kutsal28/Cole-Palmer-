using UnityEngine;
using UnityEngine.InputSystem.XR;

public class OldFpsController : MonoBehaviour
{
    public float speed = 6f;
    public float grav = 9f;
    public float sens = 2f;
    private Vector3 velo;
    public CharacterController cc;
    private float verVel;
    private float xRot = 0f;
    public Transform pCam;
    private bool isGrounded;
    public float jumph;

    void Start()
    {
        cc.GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * sens;
        float mouseY = Input.GetAxis("Mouse Y") * sens;

        xRot -= mouseY;
        xRot = Mathf.Clamp(xRot, -90f, 90f);
        pCam.localRotation = Quaternion.Euler(xRot, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        Vector3 move = transform.right * x + transform.forward * z;

        cc.Move(speed * Time.deltaTime * move);

        isGrounded = cc.isGrounded;
        Debug.Log(cc.isGrounded);

        if (!cc.isGrounded)
        {
            velo.y -= grav * Time.deltaTime;
        }
        else
        {
            velo.y = 2f;
        }

        cc.Move(velo * Time.deltaTime);

        if (isGrounded && velo.y < 0)
        {
            velo.y = 2f;
        }

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velo.y = Mathf.Sqrt(jumph * -2f * grav);
        }

        velo.y += grav * Time.deltaTime;
        cc.Move(velo * Time.deltaTime);

    }
}
