using UnityEngine;

// Enemigo que camina de un lado a otro
public class EnemigoPatrulla : MonoBehaviour
{
    public float velocidad = 2f;
    public float distancia = 3f;

    Vector3 inicio;
    int direccion = 1;
    SpriteRenderer sr;

    void Start()
    {
        inicio = transform.position;
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        transform.Translate(Vector2.right * direccion * velocidad * Time.deltaTime);

        if (transform.position.x > inicio.x + distancia) direccion = -1;
        else if (transform.position.x < inicio.x - distancia) direccion = 1;

        sr.flipX = direccion > 0;   // si mira al reves, cambiar a direccion < 0
    }
}
