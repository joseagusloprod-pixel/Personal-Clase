using UnityEngine;

public class PowerUp_Controller : MonoBehaviour
{
    public int puntos = 10;
    public AudioClip powerupSfx;

    DatosJuego gameManager;

    void Start()
    {
        // Obtenemos la referencia al GameManager para poder sumar puntos
        gameManager = GameObject.FindAnyObjectByType<DatosJuego>();
    }

    // Detecta la colisión con el jugador, suma puntos, actualiza el HUD y destruye el power-up
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            AudioManager.Instance.PlayRecogible();
            gameManager.IncrementarPuntos(puntos);
            gameManager.RecogerPowerup();
            Destroy(gameObject);
        }
    }
}
