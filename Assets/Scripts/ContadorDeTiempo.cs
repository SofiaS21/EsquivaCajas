using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ContadorDeTiempo : MonoBehaviour
{
    public TMP_Text timerText;
    float tiempo;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
         tiempo += Time.deltaTime;
         timerText.text = "Tiempo: " + tiempo.ToString("F1");
    }
}
