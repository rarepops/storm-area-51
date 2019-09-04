using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Alien : MonoBehaviour
{
    public float speed = 2;
    public GameObject model;

    public float distanceToAnimation = 0.33f;
    public float animationQuantity = 15;
    float distTravelled;

    bool abducting = false;
    public ParticleSystem ps;
    public Vector3 target;
    float angle;

    bool animBool = true;

    Terrain terrain;

    void Start()
    {
        speed = Random.Range(2, 4);
        terrain = GameObject.FindGameObjectWithTag("Terrain").GetComponent<Terrain>();
        //transform.localEulerAngles += Vector3.up * Random.Range(0, 360);
        target = RandomPosOnTerrain();
    }

    void Update()
    {
        Vector3 oldPos = transform.position;
        if (abducting)
        {
            model.transform.localEulerAngles = Vector3.zero;
            angle += 10 * Time.deltaTime;
            transform.Rotate(transform.up, angle);
            transform.position += transform.up * 2 * Time.deltaTime;
        }
        else
        {
            transform.LookAt(target,Vector3.up);
            if (Vector3.Distance(target, transform.position) < 1)
            {
                target = RandomPosOnTerrain();
            }
            else
            {
                transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
                var newY = terrain.SampleHeight(transform.position);
                transform.position = new Vector3(transform.position.x, newY, transform.position.z);
            }
            distTravelled -= Vector3.Distance(oldPos, transform.position);
            if (distTravelled < 0)
            {
                distTravelled = distanceToAnimation;
                animBool = !animBool;
            }
        }
    }

    void LateUpdate()
    {
        if (animBool)
        {
            model.transform.localEulerAngles = new Vector3(0, 0, 15);
        }
        else
        {
            model.transform.localEulerAngles = new Vector3(0, 0, -15);
        }
    }

    void OnTriggerEnter(Collider col)
    {
        if (col.tag == "Player")
        {
            GameManager.Instance.Score += 1;
            abducting = true;
            ps.Play();
            GetComponent<BoxCollider>().enabled = false;
            col.gameObject.GetComponent<KartMovementV2>().AlienPickedUp.Play();
            Invoke("Kill", 10);
        }
    }

    void Kill()
    {
        Destroy(gameObject);
    }

    Vector3 RandomPosOnTerrain()
    {
        float padding = 5;
        var randomPos = new Vector3(Random.Range(terrain.transform.position.x + padding, terrain.transform.position.x + terrain.terrainData.size.x - padding), 0, Random.Range(terrain.transform.position.z + padding, terrain.transform.position.z + terrain.terrainData.size.z - padding));
        var y = terrain.SampleHeight(randomPos);
        randomPos.y = y;
        return randomPos;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, target);
    }
}
