
using UnityEngine;

public class Movement : MonoBehaviour
{
    public float xMove;
    public float yMove;
    public float moveSpeed;
    public float currentSpeed;
    public float runSpeed;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        xMove = Input.GetAxis("Horizontal") * currentSpeed * Time.deltaTime;
        yMove = Input.GetAxis("Vertical") * currentSpeed * Time.deltaTime;

        transform.position += new Vector3(xMove, 0, yMove);

        currentSpeed = moveSpeed;
        
        if (Input.GetKey(KeyCode.LeftShift))
        {
            currentSpeed = runSpeed;
        }
    }
}
