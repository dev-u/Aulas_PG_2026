using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerProjectile : MonoBehaviour
{
    //Script para o comportamento do projétil do jogador
    
    [SerializeField] private float moveSpeed;   //Velocidade de movimento do projétil
    [SerializeField] private float lifetime;    //Tempo de vida do projétil

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();   //Obtém o RigidBody do projétil

        Destroy(gameObject, lifetime);      //Destrói o objeto do projétil após um tempo (lifetime)
    }

    private void FixedUpdate()
    {   
        //Move o projétil na direção transform.up (Setinha verde no inspetor)
        //Isso permite que mudemos para onde o projétil vai mudando sua rotação
        rb.linearVelocity = moveSpeed * transform.up;
    }

    //Detecta quando o projétil colidir com algo
    //Como o projétil em si é um Trigger, qualquer colisão conta como OnTriggerEnter
    void OnTriggerEnter2D(Collider2D collision)
    {
        //Se colide com um inimigo ou com o terreno, destrói o projétil imediatamente, ignorando o tempo de vida
        if (collision.CompareTag("Ground") || collision.CompareTag("Enemy"))
            Destroy(gameObject);
    }
}