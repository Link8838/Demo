using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpdateMove : MonoBehaviour{

    public Transform transform;
    public float speed;
    public float rotationSpeed;
    public GameObject caja;
    public int Cajas = 0;

    void Update(){
        float vm = Input.GetAxis("Vertical");//-1,0,1
        float hm = Input.GetAxis("Horizontal");

        transform.Translate(0,0,speed*Time.deltaTime*vm);
        transform.Rotate(0,rotationSpeed*Time.deltaTime*hm,0);
    }

    private void OnCollisionEnter(Collision collision){
        if (collision.gameObject.tag == "Barrera"){
            if (Cajas > 0)
            {
                Cajas--;
            }
            caja.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider collider){
        if (collider.gameObject.tag == "Caja"){
            Destroy(collider.gameObject);
            Cajas++;
            caja.SetActive(true);
        }
    }

}
