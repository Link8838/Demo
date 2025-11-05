using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class ControladorDatos : MonoBehaviour{

    public GameObject player;
    public string datosGuardado;
    DatosGuardado dg = new DatosGuardado();

    private void Awake(){
        datosGuardado = Application.dataPath + "/datos.json";
        player = GameObject.FindGameObjectWithTag("Player");
        CargarDatos();
    }

    private void Update(){
        if (Input.GetKeyDown(KeyCode.G)){
            GuadarDatos();
        }
        if (Input.GetKeyDown(KeyCode.C)){
            CargarDatos();
        }
    }

    public void GuadarDatos(){
        DatosGuardado nuevosDatos = new DatosGuardado()
        {
            frutas = player.GetComponent<MovePlayer2D>().points,
            pos = player.transform.position
        };
        string cadenaJson = JsonUtility.ToJson(nuevosDatos);

        File.WriteAllText(datosGuardado,cadenaJson);
    }

    public void CargarDatos(){
        if (File.Exists(datosGuardado)){
            string contendio = File.ReadAllText(datosGuardado);
            dg = JsonUtility.FromJson<DatosGuardado>(contendio);

            player.GetComponent<MovePlayer2D>().points = dg.frutas;
            player.transform.position = dg.pos;
        }
    }

}
