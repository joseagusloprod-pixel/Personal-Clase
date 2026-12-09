using UnityEngine;

public class ZonaMuerte : MonoBehaviour
{
    // Detecta la colisión con el jugador y lo mata al instante
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<PlayerMovement>().Morir();
        }
    }
}