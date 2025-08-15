using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CylinderSpawner : MonoBehaviour
{
    [SerializeField] private const int rowsToSpawn = 5;
    [SerializeField] private GameObject cylinderPrefab;

    private float cylinderPosY;
    private float cylinderPostZ;
    [SerializeField] private int rowCount;
    [SerializeField] private int rowPosition;

    // Start is called before the first frame update
    void Start()
    {
        rowCount = 1;
        rowPosition = 1;
        cylinderPosY = transform.position.y - rowCount;
        cylinderPostZ = 0;

        InstantiateCylinders();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) 
        {
            //InstantiateCylinderRow();
        }
        
    }

    private void InstantiateCylinderRow() 
    {
        Instantiate(cylinderPrefab, new Vector3(0, cylinderPosY-rowCount, cylinderPostZ-rowPosition), cylinderPrefab.transform.rotation);
        rowPosition--;
        if (rowPosition == 0) 
        {
            rowCount++;
            rowPosition = rowCount;
        }
    }

    private void InstantiateCylinders() 
    {
        while (rowCount <= rowsToSpawn) 
        {
            //Instantiate
            Instantiate(cylinderPrefab, new Vector3(0, cylinderPosY, cylinderPostZ), cylinderPrefab.transform.rotation);
            //Modify params and spawnPos
            rowPosition--;
            cylinderPostZ = cylinderPostZ + 2;
            //Check end of row
            if (rowPosition == 0)
            {
                rowCount++;
                rowPosition = rowCount;
                cylinderPosY = transform.position.y - rowCount;
                cylinderPostZ = (cylinderPostZ * -1) - 1;
            }
        }
        //Instantiate box
    }
}
