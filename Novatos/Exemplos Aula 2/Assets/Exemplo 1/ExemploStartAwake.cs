using UnityEngine;

public class ExemploStartAwake : MonoBehaviour
{
    private void Awake()
    {
        //Debug.Log() e suas variações mostram mensagens/informações no Console
        Debug.Log("Executando o Awake do script Exemplo1");
    }

    void Start()
    {
        Debug.Log("Executando o Start do script Exemplo1");
    }
}
