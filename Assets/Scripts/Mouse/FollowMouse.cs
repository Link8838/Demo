using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowMouse : MonoBehaviour
{

    private Camera mCamara;
    Vector3 mousePos;
    public float speed;

    private void Awake()
    {
        mCamara = Camera.main;
    }

    public void Update()
    {
        mousePos = Input.mousePosition;
        mousePos = mCamara.ScreenToWorldPoint(mousePos);

        transform.position = Vector2.Lerp(transform.position, mousePos, speed);
    }


}