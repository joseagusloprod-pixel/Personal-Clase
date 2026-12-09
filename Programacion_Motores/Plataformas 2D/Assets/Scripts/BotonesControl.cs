using UnityEngine;
using UnityEngine.SceneManagement;

public class BotonesControl : MonoBehaviour
{
    public void OnBotonJugar()
    {
        SceneManager.LoadScene("Level 1");
    }

    public void OnBotonSalir()
    {
        Application.Quit();
    }

    public void OnBotonCréditos()
    {
        SceneManager.LoadScene("Credits");
    }

    public void OnBotonMenu()
    {
        SceneManager.LoadScene("Menu");
    }

    public void OnBotonNext()
    {
        SceneManager.LoadScene("Level2");
    }
}
