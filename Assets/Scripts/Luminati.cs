using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Luminati : MonoBehaviour
{
    public AudioSource @as;
    public ParticleSystem ps;
    public GameObject model;

    bool abducting = false;
    float angle;

    void Start()
    {
        
    }

    void Update()
    {
        var pos = Vector3.zero;
        pos.y += 0.25f * Mathf.Sin(Time.time * 180 * Mathf.Deg2Rad);
        model.transform.localPosition = pos;
    }

    void OnTriggerEnter(Collider col)
    {
        if (col.tag == "Player")
        {
            GameManager.Instance.Score += 12;
            ps.Play();
            @as.Play();
            model.SetActive(false);
            Invoke("Kill", 12);
        }
    }

    void Kill()
    {
        Destroy(gameObject);
    }
}
