using UnityEngine;

public class BolaColisora : MonoBehaviour
{
    //Detecção de colisão real, quando a bola quicar no chão / nas paredes
    //LEMBRANDO: Estamos fazendo um jogo 2D, logo usamos a variação 2D da função!
    void OnCollisionEnter2D(Collision2D collision)
    {
        //Mostra no console o nome do objeto que colidiu com a bola
        Debug.Log("ENTROU na colisão com: " + collision.gameObject.name);
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        Debug.Log("SAIU da colisão com: " + collision.gameObject.name);
    }
}