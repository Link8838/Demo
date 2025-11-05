using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LateUpdateMove : MonoBehaviour
{
    public Transform transform;
    public float speed;

    void LateUpdate()
    {
        transform.Translate(0, 0, speed * Time.deltaTime);
    }
}
