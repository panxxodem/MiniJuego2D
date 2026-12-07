using UnityEngine;

// Enemigo que camina y se da vuelta al chocar con una pared o al llegar a un borde
public class EnemigoPatrulla : MonoBehaviour
{
    public float velocidad = 2f;
    public LayerMask capaSuelo;   // layer "Suelo"

    int direccion = -1;
    SpriteRenderer sr;
    Collider2D col;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }

    void Update()
    {
        Bounds b = col.bounds;
        float xFrente = direccion > 0 ? b.max.x + 0.05f : b.min.x - 0.05f;

        // hay un bloque adelante?
        bool hayPared = Physics2D.Raycast(new Vector2(xFrente, b.center.y), Vector2.right * direccion, 0.1f, capaSuelo);
        // hay suelo adelante o es un borde?
        bool haySuelo = Physics2D.Raycast(new Vector2(xFrente, b.min.y), Vector2.down, 0.3f, capaSuelo);

        if (hayPared || !haySuelo) direccion *= -1;

        transform.Translate(Vector2.right * direccion * velocidad * Time.deltaTime);
        sr.flipX = direccion > 0;   // el sprite de Kenney mira a la izquierda
    }
}