
using UnityEngine;

public class CameraRotation : MonoBehaviour
{
    private float vertRot;
    private float horizRot;
    
    public float rotSpeed;
    public float maxRot, minRot;







    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        vertRot += Input.GetAxis("Mouse X") * rotSpeed * Time.deltaTime;
        horizRot -= Input.GetAxis("Mouse Y") * rotSpeed * Time.deltaTime;

        vertRot = Mathf.Clamp(vertRot, minRot, maxRot);
        horizRot = Mathf.Clamp(horizRot, minRot, maxRot);

        transform.localRotation = Quaternion.Euler(horizRot, vertRot, 0);
    }
}
