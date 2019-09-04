using UnityEngine;

public class Rotator : MonoBehaviour
{
    public Vector3 Rotation;

    void Update()
    {
        transform.Rotate(Rotation * Time.deltaTime, Space.Self);
    }
}
