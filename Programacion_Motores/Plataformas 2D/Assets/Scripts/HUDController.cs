using TMPro;
using UnityEngine;

public class HUDController : MonoBehaviour
{
    public TextMeshProUGUI textovidas, textoTiempo, textoPowerups;


    public void setVidasTexto(int vidas)
    {
        textovidas.text = "Vidas: " + vidas;
    }

    public void setTiempoTexto(int tiempo)
    {
        int minutos = tiempo / 60;
        int segundos = tiempo % 60;

        textoTiempo.text = "Tiempo: " + minutos + ":" + segundos.ToString("00");
    }

    // Muestra los power-ups recogidos sobre el total del nivel
    public void setPowerupsTexto(int recogidos, int total)
    {
        textoPowerups.text = "Power-ups: " + recogidos + "/" + total;
    }


}
