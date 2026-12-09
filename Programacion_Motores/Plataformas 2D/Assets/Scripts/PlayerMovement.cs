using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody2D rb;
    public float velocidad = 5f;
    private float inputHorizontal;
    private SpriteRenderer sprite;
    private DatosJuego gameManager;
    public float fuerzaSalto;

    private Collider2D colliderPlayer;
    private bool saltoPulsado;
    private Animator animator;

    private bool vulnerable;

    public AudioClip saltoSfx, vidaSfx;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        colliderPlayer = GetComponent<Collider2D>();
        animator = GetComponentInChildren<Animator>();
    }

    void Start()
    {
        sprite = GetComponentInChildren<SpriteRenderer>();
        gameManager = GameObject.FindAnyObjectByType<DatosJuego>();
        vulnerable = true;
    }

    void Update()
    {
        // 1. Leemos el movimiento horizontal
        inputHorizontal = LeerInputHorizontal();

        // 2. Detectamos si pulsamos espacio para saltar
        if (Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            saltoPulsado = true;
        }

        // 3. Actualizamos los booleanos del Animator
        bool grounded = TocandoSuelo();

        animator.SetBool("isGrounded", grounded);

        animator.SetBool("isRunning",
            grounded && Mathf.Abs(inputHorizontal) > 0.01f);
    }

    void FixedUpdate()
    {
        // 4. Movimiento horizontal del jugador
        rb.linearVelocity = new Vector2(
            inputHorizontal * velocidad,
            rb.linearVelocity.y
        );

        // 5. Salto del jugador
        if (saltoPulsado)
        {
            if (TocandoSuelo())
            {
                rb.AddForce(
                    Vector2.up * fuerzaSalto,
                    ForceMode2D.Impulse
                );
                AudioManager.Instance.PlayJump();
            }

            saltoPulsado = false;
        }
    }

    void LateUpdate()
    {
        // 6. Cambiamos la dirección del sprite
        if (inputHorizontal > 0)
            sprite.flipX = false;

        else if (inputHorizontal < 0)
            sprite.flipX = true;
    }

    float LeerInputHorizontal()
    {
        float direccion = 0f;
        Keyboard teclado = Keyboard.current;

        if (teclado != null)
        {
            if (teclado.leftArrowKey.isPressed || teclado.aKey.isPressed)
            {
                direccion -= 1f;
            }
            else if (teclado.rightArrowKey.isPressed || teclado.dKey.isPressed)
            {
                direccion += 1f;
            }
        }

        return direccion;
    }

    private bool TocandoSuelo()
    {
        // 7. Comprobamos si el jugador está tocando el suelo
        Vector2 origen = new Vector2(
            colliderPlayer.bounds.center.x,
            colliderPlayer.bounds.min.y - 0.02f
        );

        RaycastHit2D toca = Physics2D.Raycast(
            origen,
            Vector2.down,
            0.1f
        );

        return toca.collider != null &&
               toca.collider.CompareTag("Ground");
    }

    public void QuitarVidas()
    {
        if (vulnerable)
        {
            vulnerable = false;
            gameManager.numVidas--;
            gameManager.ActualizarVidasHUD();
            AudioManager.Instance.PlayHit();

            if (gameManager.numVidas <= 0) gameManager.FinJuego();
            Invoke("HacerVulnerable", 1f);
            sprite.color = Color.red;
        }
    }

    // Muerte instantánea (zonas de muerte): ignora la invulnerabilidad y las vidas restantes
    public void Morir()
    {
        gameManager.numVidas = 0;
        gameManager.ActualizarVidasHUD();
        AudioManager.Instance.PlayHit();
        gameManager.FinJuego();
    }

    private void HacerVulnerable()
    {
        vulnerable = true;
        sprite.color = Color.white;
    }

    // Detecta colisiones con la meta y lleva a la escena FinNivel
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Meta"))
        {
            gameManager.FinJuego();
            SceneManager.LoadScene("Ganar");
        }
    }


}