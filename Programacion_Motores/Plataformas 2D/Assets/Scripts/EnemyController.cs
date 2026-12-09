using UnityEngine;

public class EnemyController : MonoBehaviour
{
    private Vector3 posInicio, posicionDestino;
    private bool moviendoAFin;
    public float velocidad = 2f;
    public Vector3 posFinal;
    private SpriteRenderer sprite;

    void Start()
    {
        sprite = GetComponentInChildren<SpriteRenderer>();

        // Posición inicial y primer destino
        posInicio = transform.position;
        moviendoAFin = true;
    }

    void Update()
    {
        MoverEnemigo();
    }

    // Mueve al enemigo entre la posición inicial y final
    private void MoverEnemigo()
    {
        posicionDestino = moviendoAFin ? posFinal : posInicio;
        transform.position = Vector3.MoveTowards(transform.position, posicionDestino, velocidad * Time.deltaTime);

        if (transform.position == posFinal) moviendoAFin = false;
        else if (transform.position == posInicio) moviendoAFin = true;

        // Orientación del sprite según la dirección
        sprite.flipX = !moviendoAFin;
    }

    // Detecta la colisión con el jugador y le quita una vida
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<PlayerMovement>().QuitarVidas();
        }
    }
}