using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class itemController : MonoBehaviour
{
    void Start()
    {
        
    }
    void Update()
    {
        transform.Translate(0, -0.03f, 0);
        if (transform.position.y <= -1f)
        {
            Destroy(gameObject);
        }
    }
    

}
