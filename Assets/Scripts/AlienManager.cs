using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AlienManager : MonoBehaviour
{
    public GameObject Alien;
    public Terrain terrain;
    public int MaxAliens;
    int currentAliens;

    void Start()
    {

    }

    void Update()
    {
        for (int i = currentAliens; i < MaxAliens; ++i)
        {
            ++currentAliens;
            var obj = Instantiate(Alien);
            var padding = 20;
            var randomPos = new Vector3(Random.Range(terrain.transform.position.x + padding, terrain.transform.position.x + terrain.terrainData.size.x - padding), 0, Random.Range(terrain.transform.position.z + padding, terrain.transform.position.z + terrain.terrainData.size.z - padding));
            randomPos.y = terrain.SampleHeight(randomPos);
            obj.transform.position = randomPos;
            obj.transform.parent = transform;
        }
    }
}
