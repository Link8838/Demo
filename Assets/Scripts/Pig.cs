using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pig : MonoBehaviour{

    public Rigidbody rb;
    public float speed;

    // Start is called before the first frame update
    void Start(){
        rb = this.GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update(){
        float hm = Input.GetAxis("Longaniza");
        float vm = Input.GetAxis("Chorizo");

        Vector3 mov = new Vector3(hm,0,vm);
        rb.AddForce(mov*speed);
    }
}
