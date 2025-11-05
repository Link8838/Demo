using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUp : MonoBehaviour{

    public Transform player;
    public float duration;

    private void OnTriggerEnter(Collider other){
        if(other.gameObject.tag == "Player"){
            player = other.transform;
            StopAllCoroutines();
            StartCoroutine(powerUp());
            this.gameObject.GetComponent<MeshRenderer>().enabled = false;
        }
    }

    private IEnumerator powerUp(){
        player.localScale = new Vector3(2,2,2);
        yield return new WaitForSeconds(duration);
        player.localScale = new Vector3(1,1,1);
    }

}
