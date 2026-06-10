using UnityEngine;

public class ExemploTrigger : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        //Destrói o objeto ao qual esse script está anexado quando passar pelo trigger
        Destroy(gameObject);
    }
}
