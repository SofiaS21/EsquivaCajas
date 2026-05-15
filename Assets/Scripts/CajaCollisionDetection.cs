using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CajaCollisionDetection : MonoBehaviour
{
    CajaMovement movimiento;
    
    float[] posicionesX = {-2f, 0f, 2f};

    void Start()
    {
        movimiento = GetComponent<CajaMovement>();
    }


    void OnCollisionEnter(Collision col)

    {
        Debug.Log("Colision con "+ col.gameObject.name);
        if(col.gameObject.CompareTag("Player"))
        {
            Destroy(col.gameObject);
        }
        else if(col.gameObject.CompareTag("Piso"))
        {
            int randomIndex = Random.Range(0, posicionesX.Length);

            float nuevaX = posicionesX[randomIndex];

            // reaparece arriba
            transform.position = new Vector3(nuevaX, 10f, transform.position.z); 

            movimiento.speed += 0.5f;        
        }
    }
}
