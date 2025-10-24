using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Exercise1 : MonoBehaviour
{

    [SerializeField] private int index;
    [SerializeField] private int num;

    void Start()
    {
        while (index > 0)
        {
            num++;
            index--;
            Debug.Log("num è uguale a = " + num);
            Debug.Log("index è uguale a = " + index);
        }
    }

    void Update()
    {
        
    }
}
