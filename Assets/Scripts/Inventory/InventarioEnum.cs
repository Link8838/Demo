using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventarioEnum : MonoBehaviour{

    private int[] cantidades;

    private void Awake(){
        cantidades = new int[System.Enum.GetValues(typeof(Item)).Length];
    }

    
    public void AddItem(Item tipo, int cant = 1){
        if (tipo == Item.None) return;
        cantidades[(int)tipo] += cant;
    }

    //AddItem(Item.Espada,1)
}
