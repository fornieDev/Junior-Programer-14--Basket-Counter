using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Counter : MonoBehaviour
{
    public Text CounterText;
    public TextMeshProUGUI CounterTextCustom;

    [SerializeField] private int Count = 0;

    private void Start()
    {
        Count = 0;
        CounterTextCustom.text = "Count: " + Count;
    }

    private void OnTriggerEnter(Collider other)
    {
        Count += 1;
        CounterTextCustom.text = "Count: " + Count;
        CounterText.text = "Count : " + Count;
        
    }
}
