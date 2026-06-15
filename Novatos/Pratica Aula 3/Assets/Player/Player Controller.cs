using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    //Script de controle da movimentação do Player

    //Parâmetros de controle do jogador
    [Header("Parameters")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private float jumpForce;
    [SerializeField] private float normalGravity;   //Gravidade normal, quando o jogador está subindo ou parado
    [SerializeField] private float fallGravity;     //Gravidade de quando o jogador está caindo (normalmente um pouco maior para dar uma sensação mais responsiva oa jogador)
    [SerializeField] private int extraJumps;        //Quantidade de pulos que podem ser feitos no ar

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheckPoint;    //Ponto onde é feita a checagem física de estar no chão
    [SerializeField] private Vector3 groundCheckBox;        //Tamanho da caixa de checagem
    [SerializeField] private LayerMask groundLayer;         //Layer do chão

    [Header("Projectile")]
    [SerializeField] private Transform projectileSpawnPoint;
    [SerializeField] private GameObject projectilePrefab;

    //Parâmetros extras para dar mais molho ao pulo do jogador
    //Há jump cut e coyote timer implementados (não explicarei o que são kkkkj pesquisem)
    [Header("Jump Extras")]
    [Range(0, 1)][SerializeField] private float jumpCutMultiplier;
    [SerializeField] private float coyoteTime;
    private float coyoteTimer;

    private Rigidbody2D rb;
    private int moveDirection;
    private int remainingJumps;

    //Booleanas públicas para facilitar debuggind no inspetor
    public bool isGrounded;
    public bool isLookingRight;

    private void Awake()
    {
        //Pega o RigidBody do objeto e inicializa o jogador como olhando para a direita
        //O mais comum é que sprites venham desenhados olhando para a direita, por isso o padrão de olhar para a direita
        rb = GetComponent<Rigidbody2D>();

        isLookingRight = true;
    }

    //Função que é invocada pelo componente Player Input ao detectar inputs de movimentação
    public void OnMove(InputAction.CallbackContext context)
    {
        //Lê o contexto para pegar o valor do input
        //Como o movimento é só na horizontal, pega apenas o elemento x do vetor de input
        //Mathf.Sign é usado para pegar o sinal da direção apenas (-1 esquerda, +1 direita), assim funciona com analógico de controles
        float x = context.ReadValue<Vector2>().x;

        if (Mathf.Abs(x) < 0.01f)
            moveDirection = 0;
        else
            moveDirection = (int)Mathf.Sign(x);

        //Deteca a direção de movimento e a direção que está olhando
        //Se não coincidir (andar para a esquerda e olhar para a direita), inverte o objeto
        if (moveDirection == 1 && !isLookingRight || moveDirection == -1 && isLookingRight)
        {
            isLookingRight = !isLookingRight;
            transform.localScale *= new Vector2(-1, 1);
        }
    }

    //Função que é invocada pelo componente Player Input ao detectar inputs de pulo
    public void OnJump(InputAction.CallbackContext context)
    {
        //Detecta se o contexto é uma ativação, ou seja, só aplica o código quando o input for PRESSIONADO
        //context.canceled quando o input for SOLTO
        if (context.performed && (coyoteTimer > 0 || remainingJumps > 0))    //Se coyoteTimer é maior que zero OU se tem pulos extras, pode pular
        {
            if (coyoteTimer < 0 && remainingJumps > 0)  //Se coyoteTimer NÃO é maior que zero, diminui a quantidade de pulos que podem ser feitos no ar
                remainingJumps--;

            //Primeiro zera a velocidade linear no eixo Y, para que o pulo sempre seja igual
            rb.linearVelocityY = 0;

            //Depois adiciona uma nova força no eixo Y no RigidBody do Player
            rb.AddForceY(jumpForce, ForceMode2D.Impulse);
        }

        //Zera o coyoteTimer ao soltar o botão de pulo para que evite problemas de comportamento (pulos extras podem ocorrer)
        if (context.canceled)
        {
            //Se está subindo, ou seja, durante a primeira metade do pulo:
            //Ao soltar o botão de pulo, corta a velocidade vertical pelo multiplicador (se for 1 não muda nada)
            //Isso faz com que segurar o input de pulo faça o pulo ser mais alto
            if (rb.linearVelocityY > 0)
                rb.linearVelocityY *= jumpCutMultiplier;

            coyoteTimer = 0;
        }
    }

    //Função que é invocada pelo componente Player Input ao detectar inputs de ataque
    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            //Identifica a rotação que o projétil deve assumir para ir na direção que o player está olhando
            Quaternion rotation;

            if (isLookingRight)
                rotation = Quaternion.Euler(new Vector3(0, 0, -90));
            else
                rotation = Quaternion.Euler(new Vector3(0, 0, 90));

            //Cria uma novo objeto usando o prefab do Projétil no ponto de spawn, com a rotação calculada
            Instantiate(projectilePrefab, projectileSpawnPoint.position, rotation);
        }
    }

    void Update()
    {
        //Define a gravidade atual do corpo física do Player
        //Se está caindo, ou seja, velocidade linear Y abaixo de 0, assume fallGravity, senão assume normalGravity
        rb.gravityScale = rb.linearVelocityY < 0 ? fallGravity : normalGravity;

        //Atualiza a quantidade de pulos restantes
        //Se está no chão a quantidade é a quantidade base definida no inspetor, senão continua com o que já é
        remainingJumps = isGrounded ? extraJumps : remainingJumps;

        //Atualiza o timer do coyoteTime
        //Utiliza Time.deltaTime para contabilizar tempo
        if (isGrounded)
            coyoteTimer = coyoteTime;
        else
            coyoteTimer -= Time.deltaTime;
    }

    private void FixedUpdate()
    {
        //Detecta se o jogador está no chão
        //Faz um cálculo físico para ver se há colisão com a groundLayer na posição groundCheckPoint, usando o tamnho da groundCheckBox
        isGrounded = Physics2D.OverlapBox(groundCheckPoint.position, groundCheckBox, 0, groundLayer);
        rb.linearVelocityX = moveDirection * moveSpeed;
    }

    //Se colidir com o inimigo, MORRE!
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
            Destroy(gameObject);
    }
}