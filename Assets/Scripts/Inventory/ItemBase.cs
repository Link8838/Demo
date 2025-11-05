using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Items/ItemBase")]
public class ItemBase : ScriptableObject{

    public string ItemName;
    public string descripcion;
    public int maxStack;
}
