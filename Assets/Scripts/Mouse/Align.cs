using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Align : MonoBehaviour
{
    private Camera mCamara;
    Vector3 mousePos;
    public float speed;

    private void Awake()
    {
        mCamara = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        mousePos = mCamara.ScreenToWorldPoint(Input.mousePosition);

        Vector3 rotation = mousePos - this.transform.position;
        float rotz = Mathf.Atan2(rotation.y, rotation.x) * Mathf.Rad2Deg;

        float newAngle = Mathf.MoveTowardsAngle(transform.eulerAngles.z, rotz, speed * Time.deltaTime);

        transform.rotation = Quaternion.Euler(0, 0, newAngle);
    }
}
