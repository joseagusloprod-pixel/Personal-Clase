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

    public void setPowerupsTexto(int powerups)
    {
        textoPowerups.text = "Power-ups: " + powerups;
    }


}
