using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class gameManager : MonoBehaviour
{

    public Text timeText;
    public Text score;
    public float time = 30.0f;
    float point = 0f;
    public GameObject generater;

    


    public void GetApple()
    {
        point += 100;
    }

    public void GetBomb()
    {
        point /= 2;
    }

    private void Update()
    {

        time -= Time.deltaTime;
        timeText.text = time.ToString();
        score.text = point.ToString() + "p";

        if (time < 0)
        {
            time = 0f;
            generater.GetComponent<itemGenerater>().SetParameter(10000.0f, 0, 0);
        }
        else if (0 <= time && time < 5)
        {
            generater.GetComponent<itemGenerater>().SetParameter(0.7f, -0.04f, 3);
        }
        else if(5 <= time && time < 12)
        {
            generater.GetComponent<itemGenerater>().SetParameter(0.5f, -0.05f, 6);
        }
        else if (12 <= time && time < 23)
        {
            generater.GetComponent<itemGenerater>().SetParameter(0.8f, -0.04f, 4);
        }
        else if (23 <= time && time < 30)
        {
            generater.GetComponent<itemGenerater>().SetParameter(1.0f, -0.03f, 2);
        }
    }
}
