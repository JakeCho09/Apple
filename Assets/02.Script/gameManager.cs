using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class gameManager : MonoBehaviour
{

    public Text timeText;
    public Text score;
    float time = 30.0f;
    float point = 0f;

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
    }
}
