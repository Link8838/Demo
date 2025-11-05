using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bala : MonoBehaviour{

    public float bulletSpeed;
    Rigidbody2D rb2d;

    Camera mCamera;
    Vector3 mousePos;

    private void Awake(){
        mCamera = Camera.main;
    }

    // Start is called before the first frame update
    void Start(){
        rb2d = GetComponent<Rigidbody2D>();
        mousePos = mCamera.ScreenToWorldPoint(Input.mousePosition);

        Vector3 dir = mousePos - this.transform.position;
        Vector3 rotation = this.transform.position - mousePos;

        rb2d.velocity = new Vector2(dir.x,dir.y).normalized*bulletSpeed;
        float rotZ = Mathf.Atan2(rotation.y, rotation.x)*Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0,0,rotZ+180);

        Destroy(this.gameObject,3.5f);
    }
}
