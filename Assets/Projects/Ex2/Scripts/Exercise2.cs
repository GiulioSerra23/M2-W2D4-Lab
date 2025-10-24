using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Exercise2 : MonoBehaviour
{
    [SerializeField] private int[] numbers = new int[4];

    void Start()
    {
        for (int i = 0; i < numbers.Length; i++) 
        {
            numbers[i] = i + 1;
        }

        Debug.Log("somma= "+ (numbers[0] + numbers[1] + numbers[2] + numbers[3]) );
        Debug.Log("prodotto= "+ numbers[0] * numbers[1] * numbers[2] * numbers[3]);
    }

    void Update()
    {
        
    }
}
