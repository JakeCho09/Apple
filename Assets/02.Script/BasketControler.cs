using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasketControler : MonoBehaviour
{
    public AudioClip appleSE;
    public AudioClip bombSE;
    AudioSource aud;
    public GameObject Score;

    private void Start()
    {
        aud = GetComponent<AudioSource>();
    }
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit, Mathf.Infinity))
            {
                float x = Mathf.RoundToInt(hit.point.x);
                float z = Mathf.RoundToInt(hit.point.z);
                transform.position = new Vector3(x, 0, z);
            }
        }

        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Apple"))
        {
            aud.PlayOneShot(appleSE);
            Score.GetComponent<gameManager>().GetApple();
        }
        if (other.gameObject.CompareTag("Bomb"))
        {
            aud.PlayOneShot(bombSE);
            Score.GetComponent<gameManager>().GetBomb();
        }

        Destroy(other.gameObject);
    }



    //if(Input.GetKeyDown(KeyCode.A) && transform.position.x != -1)
    //{
    //    transform.Translate(-1, 0, 0);
    //}

    //if (Input.GetKeyDown(KeyCode.D) && transform.position.x != 1)
    //{
    //    transform.Translate(1, 0, 0);
    //}

    //if (Input.GetKeyDown(KeyCode.W) && transform.position.z != 1)
    //{
    //    transform.Translate(0, 0, 1);
    //}

    //if (Input.GetKeyDown(KeyCode.S) && transform.position.z != -1)
    //{
    //    transform.Translate(0, 0, -1);
    //}
}
