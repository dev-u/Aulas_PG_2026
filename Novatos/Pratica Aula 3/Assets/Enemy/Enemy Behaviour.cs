using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyBehaviour : MonoBehaviour
{
    //Comportamento de um inimigo que anda de um lado para o outro apenas
    [SerializeField] private float moveSpeed;

    private Rigidbody2D rb;
    private int moveDirection = 1;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        rb.linearVelocityX = moveDirection * moveSpeed;
    }

    //Quando entrar em um trigger, verifica se é uma Borda
    //Se for, o inimigo chegou na borda de seu movimento, então inverte sua direção de movimento
    //Também inverte sua escala
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Border"))
        {
            moveDirection *= -1;
            transform.localScale *= new Vector2(-1, 1);
        }

        else if (collision.CompareTag("Player Projectile")) //Se o trigger for um projétil do player, MORRE
            Destroy(gameObject);
    }
}