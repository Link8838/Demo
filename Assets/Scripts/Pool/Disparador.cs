using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class Disparador : MonoBehaviour{

    private ObjectPool<Bala> balasPool;
    public Bala bala;

    public float entreDisparos, tSigDis = 0f;

    // Update is called once per frame
    void Update(){
        if (tSigDis > 0){
            tSigDis -= Time.deltaTime;
        }

        if (Input.GetKeyDown(KeyCode.K) && tSigDis <= 0)
        {
            Disparar();
            tSigDis = entreDisparos;
        }
    }

    private void Start(){
        balasPool = new ObjectPool<Bala>(() =>
        {
            Bala aux = Instantiate(bala, this.transform.position, Quaternion.identity);
            aux.AsignarAccion(DesactivarBala);
            return aux;
        }, bala => {
            bala.transform.position = this.transform.position;
            bala.gameObject.SetActive(true);
        }, bala =>
        {
            bala.gameObject.SetActive(false);
        }, bala =>
        {
            Destroy(bala.gameObject);
        },true,10,100);
    }

    void Disparar(){
        balasPool.Get();
    }

    public void DesactivarBala(Bala bala){
        balasPool.Release(bala);
    }

}
