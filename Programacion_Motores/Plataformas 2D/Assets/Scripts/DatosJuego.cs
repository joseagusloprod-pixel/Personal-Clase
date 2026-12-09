using UnityEngine;
using UnityEngine.SceneManagement;

public class DatosJuego : MonoBehaviour
{
    public int numVidas;
    public int puntuacion;
    [SerializeField] private HUDController hudController;
    public int tiempoNivel;

    private float tiempoRestante;
    private int ultimoSegundoMostrado;
    private int powerupsTotales;
    private int powerupsRecogidos;
    private bool juegoTerminado;

    void Start()
    {
        puntuacion = 0;
        juegoTerminado = false;
        hudController = GameObject.Find("HUD").GetComponent<HUDController>();

        // Cuenta atrás
        tiempoRestante = tiempoNivel;
        ultimoSegundoMostrado = tiempoNivel;

        // Power-ups: total en el nivel y recogidos hasta ahora
        powerupsTotales = GameObject.FindGameObjectsWithTag("Powerup").Length;
        powerupsRecogidos = 0;

        hudController.setTiempoTexto(tiempoNivel);
        hudController.setVidasTexto(numVidas);
        hudController.setPowerupsTexto(powerupsRecogidos, powerupsTotales);
    }

    void Update()
    {
        if (juegoTerminado) return;

        // Cuenta atrás del nivel
        tiempoRestante -= Time.deltaTime;

        // Solo actualizamos el HUD cuando cambia el segundo mostrado
        int segundos = Mathf.CeilToInt(Mathf.Max(tiempoRestante, 0f));
        if (segundos != ultimoSegundoMostrado)
        {
            ultimoSegundoMostrado = segundos;
            hudController.setTiempoTexto(segundos);
        }

        // Se acabó el tiempo
        if (tiempoRestante <= 0f)
        {
            FinJuego();
        }
    }

    public void IncrementarPuntos(int puntos)
    {
        puntuacion += puntos;
        Debug.Log(" NUEVA PUNTUACIÓN: " + puntuacion);
    }

    // Se llama cada vez que el jugador recoge un power-up
    public void RecogerPowerup()
    {
        powerupsRecogidos++;
        hudController.setPowerupsTexto(powerupsRecogidos, powerupsTotales);
    }

    // Se llama cada vez que el jugador pierde una vida
    public void ActualizarVidasHUD()
    {
        hudController.setVidasTexto(Mathf.Max(numVidas, 0));
    }

    public void FinJuego()
    {
        if (juegoTerminado) return; // evita ejecutarlo dos veces (vidas + tiempo)
        juegoTerminado = true;

        AudioManager.Instance.PlayDead();
        Debug.Log("Fin del juego");
        SceneManager.LoadScene("FinNivel");
    }

    public void GanarJuego()
    {
        Debug.Log("Has ganado el juego");
    }
}
