using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Plataforma : MonoBehaviour{

    public Transform[] puntos;
    public int puntoActual = 0;
    public float speed;

    // Update is called once per frame
    void Update(){
        this.transform.position = Vector3.MoveTowards(this.transform.position, puntos[puntoActual].position,speed*Time.deltaTime);
        if (Vector3.Distance(this.transform.position,puntos[puntoActual].position) < 0.5f)
        {
            if (puntoActual == puntos.Length-1)
            {
                puntoActual = 0;
            }
            else
            {
                puntoActual++;
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        var player = collision.gameObject.GetComponent<MovePlayer2D>();
        if(player != null)
        {
            player.SetParent(this.transform);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        var player = collision.gameObject.GetComponent<MovePlayer2D>();
        if (player != null)
        {
            player.ResetParent();
        }
    }

}
