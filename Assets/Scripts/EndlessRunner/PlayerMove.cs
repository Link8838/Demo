using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlayerMove : MonoBehaviour{

    public float speed;
    public float puntos;
    public int vidas = 3;
    float tiempo;

    public TMP_Text vidasText;
    public TMP_Text PuntosText;

    public AudioClip grito;
    public AudioSource audio;

    public GameObject gameOverScreen;

    public float tiempoDeEspera;
    public float tiempoActual;

    // Update is called once per frame
    void Update(){
        float hm = Input.GetAxis("Horizontal");

        this.transform.Translate(speed*Time.deltaTime*hm,0,0);

        tiempo += Time.deltaTime;
        if (tiempo >= 5.0f){
            puntos += 1.0f;
            tiempo = 0;
        }

        vidasText.text = vidas.ToString();
        PuntosText.text = puntos.ToString();

        if (vidas <= 0){
            gameOverScreen.SetActive(true);
            Time.timeScale = 0;
        }

        if (tiempoActual > tiempoDeEspera){
            if (Input.GetButton("Jump")){
                audio.PlayOneShot(grito);
                tiempoActual = 0;
            }
        }

        if (Input.GetKey(KeyCode.L)){
            Application.Quit();
        }

        tiempoActual += Time.deltaTime;
    }

    private void OnCollisionEnter(Collision collision){
        if(collision.gameObject.tag == "Barrera" || collision.gameObject.tag == "Coche"){
            Destroy(collision.gameObject);
            audio.PlayOneShot(grito);
            vidas -= 1;
        }
    }
}
