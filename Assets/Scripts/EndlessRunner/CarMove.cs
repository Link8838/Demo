using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarMove : MonoBehaviour{

    public float speed;

    private void Update(){
        this.transform.Translate(0,0,speed*Time.deltaTime);
    }

}
