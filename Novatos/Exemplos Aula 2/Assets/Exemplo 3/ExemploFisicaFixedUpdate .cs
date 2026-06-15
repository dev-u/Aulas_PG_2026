using UnityEngine;

//Exemplo da diferença de comportamento da física nos updates diferentes
public class ExemploFisicaFixedUpdate : MonoBehaviour
{
    private Rigidbody2D rb;

    void Awake()
    {
        //GetComponent, tenta pegar um componente que está anexado ao mesmo GameObject que esse script
        rb = GetComponent<Rigidbody2D>(); 

        if (rb == null)
            Debug.LogError("O objeto precisa de um RigidBody!");
    }

    //Aplica uma força ao corpo físico no eixo X
    void FixedUpdate()
    {
        rb.AddForceX(5f, ForceMode2D.Force);
    }
}
