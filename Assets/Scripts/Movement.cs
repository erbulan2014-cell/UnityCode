using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    public int speed = 10;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");
        Vector3 movementVector = new Vector3(moveHorizontal,0,moveVertical);
        Vector3 movementVector2 = new Vector3(moveHorizontal,2,moveVertical);
        Vector3 movementVector3 = new Vector3(moveHorizontal,-5,moveVertical);
        if (Input.GetKey(KeyCode.A) )
            transform.position = transform.position + movementVector * speed * Time.deltaTime;
        if (Input.GetKey(KeyCode.D) )
            transform.position = transform.position + new Vector3(speed * Time.deltaTime, 0 , 0);
        if (Input.GetKey(KeyCode.W))
            transform.position = transform.position + movementVector2 * speed * Time.deltaTime;
        if (Input.GetKey(KeyCode.S))
            transform.position = transform.position + movementVector3 * speed * Time.deltaTime;
    }
}
