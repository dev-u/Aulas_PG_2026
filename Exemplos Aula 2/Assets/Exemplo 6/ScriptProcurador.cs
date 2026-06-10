using UnityEngine;

public class ScriptProcurador : MonoBehaviour
{
    private ScriptProcurado scriptProcurado;
    private GameObject objetoProcurado;

    //Procura por scripts e objetos no START, depois que já foram
    void Start()
    {
        //Find procura um SCRIPT na cena
        scriptProcurado = FindAnyObjectByType<ScriptProcurado>();
        Debug.Log("Valor do script procurado é: " + scriptProcurado.valor);


        //FindWithTag procura um OBJETO na cena
        objetoProcurado = GameObject.FindWithTag("ObjetoProcurado");
        Debug.Log("Nome do objeto procurado é: " + objetoProcurado.name);

        SpriteRenderer rendererObjeto = objetoProcurado.GetComponent<SpriteRenderer>();

        if (rendererObjeto != null)
            Debug.Log("O sprite do objeto procurado é um: " + rendererObjeto.sprite);
        else
            Debug.LogWarning("O objeto procurado está sem um sprite renderer!");
    }
}
