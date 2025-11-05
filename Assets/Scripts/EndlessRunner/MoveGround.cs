using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveGround : MonoBehaviour{

    public float trackSpeed;

    private void Update(){
        this.transform.Translate(trackSpeed * Time.deltaTime, 0, 0);
    }

}
