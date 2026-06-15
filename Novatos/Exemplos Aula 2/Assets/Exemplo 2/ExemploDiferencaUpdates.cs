using UnityEngine;

//Exemplo para mostrar a diferença no tempo de execução entre os updates
public class ExemploDiferencaUpdates : MonoBehaviour
{
    [SerializeField] private bool showLogUpdate;
    public bool showLogFixedUpdate;

    void Update()
    {
        if (showLogUpdate)
            Debug.Log("Log do UPDATE!");
    }

    void FixedUpdate()
    {
        if (showLogFixedUpdate)
            Debug.Log("Log do FIXED UPDATE!");
    }
}
