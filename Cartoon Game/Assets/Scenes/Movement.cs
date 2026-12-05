using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class Movement : MonoBehaviour
{
    public float xMove;
    public float yMove;
    public float moveSpeed;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        xMove = Input.GetAxis("Horizontal") * moveSpeed * Time.deltaTime;
        yMove = Input.GetAxis("Vertical") * moveSpeed * Time.deltaTime;

        transform.position += new Vector3(xMove, 0, yMove);

        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            
        }
    }
}
