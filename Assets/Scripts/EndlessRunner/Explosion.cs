using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Explosion : MonoBehaviour{

    public float tiempoVida = 1;
    public GameObject exp;

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player"){
            Instantiate(exp, this.transform.position, Quaternion.identity);
            Destroy(this.gameObject);
        }
    }

}
