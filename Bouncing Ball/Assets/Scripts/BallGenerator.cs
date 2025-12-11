using NUnit.Framework;
using TreeEditor;
using UnityEngine;
using System.Collections.Generic;


public class BallGenerator : MonoBehaviour
{

    public GameObject mainBall;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        List<Color> colors = new List<Color>()
        {
            Color.yellow,
            Color.red,
            Color.orange,
            Color.blue,
            Color.black,
            Color.blue,
            Color.yellow,
            Color.maroon,
            Color.green,
            Color.purple,
            Color.green,
            Color.maroon,
            Color.orange,
            Color.red,
            Color.purple
        };

        float radius = mainBall.transform.localScale.x * 0.5f;
        float spacing = radius * 3f;
        SpawnBall(transform.position, colors[0]);
        int color = 1;
        for (int row = 1; row <= 3; row++)
        {
            Vector3 spawnPos = transform.position;
            int noOfBalls = row + 1;
            spawnPos -= transform.right * spacing * row;
            spawnPos += (transform.forward * spacing * row)/2;
            SpawnBall(spawnPos, colors[color]);
            color++;
            for (int i = 0; i < noOfBalls-1; i++)
            {
                spawnPos -= transform.forward * spacing;
                SpawnBall(spawnPos, colors[color]);
                color++;
            }
        }
    }

    void SpawnBall(Vector3 spawnPos, Color color)
    {
        GameObject newBall = Instantiate(mainBall, spawnPos, Quaternion.identity);

        float scale = Random.Range(0.5f, 1.5f);
        newBall.transform.localScale = Vector3.one * scale;
        Vector3 pos = newBall.transform.position;
        pos.y = scale * 0.5f;
        newBall.transform.position = pos;

        SpherePhysics physics = newBall.GetComponent<SpherePhysics>();

        float massScale = Random.Range(0.5f, 1.5f);
        physics.mass = massScale;

        Renderer r = newBall.GetComponent<Renderer>();
        r.material.color = color;
    }
}
