using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private GameObject sphere;
    //private float randonSpawnPosZ;
    //private double desviacionCasiCero;
    //private float desviacionCasiCeroFloat;
    private const float falsaDesviación = 0.0001f;
    private float probabilidad;

    // Start is called before the first frame update
    void Start()
    {
        //desviacionCasiCero = 1 / double.PositiveInfinity;
        //desviacionCasiCeroFloat = (float)desviacionCasiCero;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0)) // 0 = botón izquierdo, 1 = derecho, 2 = medio
        {
            InstantiateSphere();
        }

    }

    private void InstantiateSphere()
    {
        //randonSpawnPosZ = Random.Range(-1.85f, 1.85f);
        //Instantiate(sphere, new Vector3(transform.position.x,transform.position.y,randonSpawnPosZ), sphere.transform.rotation);
        
        probabilidad = Random.Range(0f, 1f);
        if (probabilidad < 0.5)
        {
            Instantiate(sphere, new Vector3(0, 15, falsaDesviación), sphere.transform.rotation);
            Debug.Log("Esfera instanciada con la desviación positiva");
        }
        else 
        {
            Instantiate(sphere, new Vector3(0, 15, -falsaDesviación), sphere.transform.rotation);
            Debug.Log("Esfera instanciada con la desviación negativa");
        }
    }
}
