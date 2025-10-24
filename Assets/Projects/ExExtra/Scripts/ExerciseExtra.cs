using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class ExerciseExtra : MonoBehaviour
{
    [SerializeField] private int moltiplicatore;

    void Start()
    {
        for (int i = 0; i <= 10; i++)
        {
            int prodotto = i * moltiplicatore;
            Debug.Log(prodotto);
        }
    }

    void Update()
    {
        
    }
}
