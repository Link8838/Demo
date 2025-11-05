using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnObstacles : MonoBehaviour{

    public Transform[] spawns = new Transform[4];
    public GameObject[] obst = new GameObject[6];
    public Transform pista;

    private void Awake(){

        for (int i = 0; i < 4; i++){
            Transform punto = spawns[i];

            if (punto.childCount > 0) {
                for(int c = punto.childCount-1; c >=0; c--){
                    Destroy(punto.GetChild(c).gameObject);
                }
            }
            GameObject prefab = obst[Random.Range(0,6)];
            GameObject obj = Instantiate(prefab,punto.position,punto.rotation);

            obj.transform.parent = punto;
            obj.name = prefab.name;
        }
    }


}
