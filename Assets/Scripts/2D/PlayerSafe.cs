using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerSafe : MonoBehaviour{

    public TMP_Text texto;

    private void LoadSettings(){
        if (PlayerPrefs.HasKey("Puntos")){
            texto.text = PlayerPrefs.GetInt("Puntos").ToString();
        }
    }

    public void SaveData(int points){
        PlayerPrefs.SetInt("Puntos", points);
    }

}
