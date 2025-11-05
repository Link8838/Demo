using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnTrack : MonoBehaviour{

    public GameObject track;
    public Transform end;

    private void OnTriggerEnter(Collider other){
        if(other.gameObject.tag == "Player"){
            Instantiate(track,end.position,end.rotation);
        }
    }

}
