using UnityEngine;

public class playerScript : MonoBehaviour
{
    public float speed = 0.1f;
    public float pitch;
    public float yaw;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        pitch -= Input.GetAxis("Mouse Y")*speed;
        if (pitch < -4) pitch = -4;
        else if (pitch > 4)pitch = 4;

        yaw += Input.GetAxis("Mouse X") * speed;
        if (yaw < -25) yaw = -25;
        else if (yaw > 25) yaw = 25;

        transform.eulerAngles = new Vector3(pitch, yaw, 0);

        if(Input.GetMouseButtonDown(0))
            DetectColissionRayCast();


    }
    public void DetectColissionRayCast()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.forward, out hit))
        {
            Debug.DrawLine(transform.position, hit.point);  
            GameObject obj = hit.transform.gameObject;
            if(obj.tag == "bullet")
            {
                Destroy(obj);
            }
        }
    }
}
