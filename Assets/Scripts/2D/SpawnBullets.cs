using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnBullets : MonoBehaviour{

    public GameObject bala;
    public Transform padre;

    public float entreDisparos, tSigDis = 0f;

    // Update is called once per frame
    void Update(){
        //if (Input.GetKeyDown(KeyCode.K)){
        //    Instantiate(bala, this.transform.position, Quaternion.identity,padre);
        //}

        if (tSigDis > 0)
        {
            tSigDis -= Time.deltaTime;
        }

        if (Input.GetKeyDown(KeyCode.K) && tSigDis <= 0)
        {
            Instantiate(bala, this.transform.position, Quaternion.identity, padre);
            tSigDis = entreDisparos;
        }
    }  
}
