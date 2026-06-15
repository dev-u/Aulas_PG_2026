using UnityEngine;

//Limita o fps para analisarmos a diferença de comportamento do Update e FixedUpdate
public class LimitaFPS : MonoBehaviour
{
    //Range limita os possíveis valores da varíavel no inspetor
    [Range(30, 500)][SerializeField] private int limite;

    void Awake()
    {
        Application.targetFrameRate = limite;
    }
}
