using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Launch : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private GameObject spherePrefab;
    [SerializeField] private float launchForce;
    [SerializeField] private float launchModifier;

    void Start()
    {
        launchForce = 0.0f;
        launchModifier = 25.0f;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButton(0)) 
        {
            launchForce += Time.deltaTime;
        }
        if (Input.GetMouseButtonUp(0)) 
        {
            GameObject sphere = Instantiate(spherePrefab, transform.position,transform.rotation);
            Rigidbody rb = sphere.GetComponent<Rigidbody>(); 
            if (rb != null)
            {
                rb.AddForce(new Vector3(-1,1,0) * launchForce * launchModifier, ForceMode.Impulse);
            }
            launchForce = 0.0f;
        }
    }
}
