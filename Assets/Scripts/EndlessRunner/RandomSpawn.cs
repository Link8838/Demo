using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomSpawn : MonoBehaviour{


    public Vector3 area;
    public Vector3 origin;
    public float x, z;
    public GameObject algo;

    public void Start()
    {
        origin = this.transform.position;
        Vector3 newPos = new Vector3(Random.Range(-8,9),0,Random.Range(-45,46));
        Instantiate(algo,newPos,this.transform.rotation);
    }

    private void OnDrawGizmosSelected(){
        Gizmos.DrawWireCube(origin, area);
    }

}
