using UnityEngine;

public class Parallax : MonoBehaviour
{
    public float cantidadParallax = 0.5f;
    private Transform camara;
    Vector3 ultimaPosicionCamara;

    void Start()
    {
        camara = Camera.main.transform;
        ultimaPosicionCamara = camara.position;
    }

    
    void LateUpdate()
    {
        Vector3 movimientoFondo = camara.position - ultimaPosicionCamara;
        transform.position += new Vector3(movimientoFondo.x * cantidadParallax, movimientoFondo.y * cantidadParallax, 0);
        ultimaPosicionCamara = camara.position;
    }
}
