using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AlienSpawnerEnd : MonoBehaviour
{
    public GameObject alienPrefab;
    public Terrain terrain;

    void Start()
    {
        if (GameManager.Instance)
        {
            for (int i = 0; i < GameManager.Instance.Score; ++i)
            {
                SpawnAlien();
            }
        }
        else
        {
            for (int i = 0; i < 12; ++i)
            {
                SpawnAlien();
            }
        }
    }

    void SpawnAlien()
    {
        var prefab = Instantiate(alienPrefab);
        var pos = transform.position + Random.insideUnitSphere * 10;
        var newY = terrain.SampleHeight(pos);
        prefab.transform.position = new Vector3(pos.x, newY, pos.z);
        prefab.transform.localEulerAngles = new Vector3(0, Random.Range(0, 360), 0);
        prefab.transform.parent = transform;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Quit();
            Debug.Log("Application Quit");
        }
    }

    static void Quit()
    {
        Application.Quit();
    }
}
