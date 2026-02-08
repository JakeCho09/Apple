using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class itemGenerater : MonoBehaviour
{
    public GameObject applePrefab;
    public GameObject bombPrefab;
    GameObject gm;
    float spawn = 1.0f;
    float delta = 0f;
    public int ratio = 2;
    public float score = 0f;

    public float speed = -0.03f;

    public void SetParameter(float spawn, float speed, int ratio)
    {
        this.spawn = spawn;
        this.speed = speed;
        this.ratio = ratio;
    }
    void Update()
    {
        delta += Time.deltaTime;

        if(delta > spawn)
        {
            delta = 0f;
            int gg = Random.Range(1, 11);
            int x = Random.Range(-1, 2);
            int z = Random.Range(-1, 2);

            if (gg <= ratio)
            {
                GameObject bomb = Instantiate(bombPrefab);
                bomb.transform.Translate(x, 3, z);
            }
            else
            {
                GameObject item = Instantiate(applePrefab);
                item.transform.Translate(x, 3, z);
                score = score++;
            }
        }

    }
}
