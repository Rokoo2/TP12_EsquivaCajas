using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour

{
   // Start is called before the first frame update
    public float minX = -5f;
    public float maxX = 5f;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
        {
            transform.Translate(-2,0,0);
        }

        if(Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        {
            transform.Translate(2,0,0);
        }

        float clampedX = Mathf.Clamp(transform.position.x, minX, maxX);
        transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);
    }

void OnCollisionEnter(Collision col)
{
    if(col.gameObject.CompareTag("Caja"))
    {
        GameObject.Find("Timer").GetComponent<Timer>().gameOver = true;

        Destroy(col.gameObject);

        Destroy(gameObject);
    }
}
}