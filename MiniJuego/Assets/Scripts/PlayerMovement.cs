using UnityEngine;

// Movimiento del jugador: izquierda/derecha, salto y sonido de salto
public class PlayerMovement : MonoBehaviour
{
    public float velocidad = 5f;
    public float fuerzaSalto = 12f;
    public Transform checkSuelo;        // objeto vacio en los pies del personaje
    public float radioSuelo = 0.15f;
    public LayerMask capaSuelo;         // layer "Suelo"
    public AudioClip sonidoSalto;

    Rigidbody2D rb;
    SpriteRenderer sr;
    AudioSource audioSource;
    float movX;
    bool enSuelo;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        movX = Input.GetAxisRaw("Horizontal");

        // girar el sprite segun la direccion
        if (movX > 0) sr.flipX = false;
        else if (movX < 0) sr.flipX = true;

        enSuelo = Physics2D.OverlapCircle(checkSuelo.position, radioSuelo, capaSuelo);

        if (Input.GetButtonDown("Jump") && enSuelo)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaSalto);
            if (sonidoSalto != null) audioSource.PlayOneShot(sonidoSalto);
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(movX * velocidad, rb.linearVelocity.y);
    }
}
