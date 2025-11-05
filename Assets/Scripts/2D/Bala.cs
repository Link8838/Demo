using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class Bala : MonoBehaviour{

    public float bulletSpeed;
    Rigidbody2D rb2d;

    Camera mCamera;
    Vector3 mousePos;

    private Action<Bala> desactivarBala;

    private void Awake(){
        mCamera = Camera.main;
    }

    private void OnEnable(){
        rb2d = GetComponent<Rigidbody2D>();
        mousePos = mCamera.ScreenToWorldPoint(Input.mousePosition);

        Vector3 dir = mousePos - this.transform.position;
        Vector3 rotation = this.transform.position - mousePos;

        rb2d.velocity = new Vector2(dir.x, dir.y).normalized * bulletSpeed;
        float rotZ = Mathf.Atan2(rotation.y, rotation.x) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0, 0, rotZ + 180);

        StartCoroutine(DesactivarTiempo());
    }


    public void AsignarAccion(Action<Bala> desactivar){
        desactivarBala = desactivar;
    }

    IEnumerator DesactivarTiempo(){
        yield return new WaitForSeconds(2.0f);
        desactivarBala(this);
    }
}
