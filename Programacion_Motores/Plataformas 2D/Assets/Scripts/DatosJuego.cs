using Unity.VisualScripting;
using UnityEngine;

public class DatosJuego : MonoBehaviour
{
    public int numVidas;
    public int puntuacion;
    [SerializeField] private HUDController hudController;
    public int tiempoNivel;

    void Start()
    {
        puntuacion = 0;
        hudController = GameObject.Find("HUD").GetComponent<HUDController>();

        hudController.setTiempoTexto(tiempoNivel);
        hudController.setVidasTexto(numVidas);
        hudController.setPowerupsTexto(GameObject.FindGameObjectsWithTag("Powerup").Length);
    }

    public void IncrementarPuntos(int puntos)
    {
        puntuacion += puntos;
        Debug.Log(" NUEVA PUNTUACIÓN: " + puntuacion);
    }

    public void FinJuego()
    {
        Debug.Log("Fin del juego");
    }

    public void GanarJuego()
    {
        Debug.Log("Has ganado el juego");
    }
}