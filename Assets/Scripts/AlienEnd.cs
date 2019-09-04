using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AlienEnd : MonoBehaviour
{
    public float Multiplier;
    public Vector3 Angles;
    public Vector3 AnglesSpeed;
    public Vector3 Magnitude;

    void Start()
    {
        Multiplier = Random.Range(0, 3);

        Angles.x = Random.Range(-360, 360);
        Angles.y = Random.Range(-360, 360);
        Angles.z = Random.Range(-360, 360);

        AnglesSpeed.x = Random.Range(-32, 32);
        AnglesSpeed.y = Random.Range(-360, 360);
        AnglesSpeed.z = Random.Range(-32, 32);

        Magnitude.x = Random.Range(-25, 25);
        Magnitude.y = Random.Range(-6,6);
        Magnitude.z = Random.Range(-25, 25);
    }

    void Update()
    {
        Angles.x += AnglesSpeed.x * Time.deltaTime * Multiplier;
        Angles.y += AnglesSpeed.y * Time.deltaTime;
        Angles.z += AnglesSpeed.z * Time.deltaTime * Multiplier;
        transform.localEulerAngles = new Vector3(Magnitude.x * Mathf.Sin(Angles.x * Mathf.Deg2Rad), Angles.y, Magnitude.z * Mathf.Sin(Angles.z * Mathf.Deg2Rad));

        Angles.x %= 360;
        Angles.y %= 360;
        Angles.z %= 360;
    }
}
