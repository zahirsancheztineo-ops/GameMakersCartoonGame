using UnityEngine;


public class Rotation : MonoBehaviour
{

    public float rotationSpeed;
    public GameObject targetObject;
    public enum rotationTypes
    {
        Rotate,
        RotateAround,
        LookAtObject
    }

    public rotationTypes rotationStates;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        switch (rotationStates) 
        
        {
            case rotationTypes.Rotate:
                BasicRotation();
                break;
            case rotationTypes.RotateAround:
                RotateAroundObj(); 
                break;
            case (rotationTypes.LookAtObject):
                LookAtObject(); 
                break;

        }
    }
    public void BasicRotation()
    {
        transform.Rotate(0, rotationSpeed * Time.deltaTime,0);

    }

    public void RotateAroundObj()
    {
        transform.RotateAround(targetObject.transform.position, Vector3.up, rotationSpeed * Time.deltaTime);
    }

    public void LookAtObject()
    {
     transform.LookAt(targetObject.transform.position);

    }



}



