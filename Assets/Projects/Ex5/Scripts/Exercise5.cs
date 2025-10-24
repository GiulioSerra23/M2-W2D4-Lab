using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Exercise5 : MonoBehaviour
{
    [SerializeField] int numberToFind;
    [SerializeField] int arraySize;
    [SerializeField] int numberOffset;

    void Start()
    {
        int[] numbers = new int[arraySize];

        for (int i = 0; i < numbers.Length; i++)
        {
            numbers[i] = i + 1;
            int casualNumber = Random.Range(numberToFind - numberOffset, numberToFind + numberOffset);

            if (casualNumber == numberToFind)
            {
                Debug.Log("Found-->" + numberToFind);
            }
            else
            {
                Debug.Log("Not Found");
            }

        }

        Debug.Log("Iterations Finished");
    }

    void Update()
    {
        
    }
}
