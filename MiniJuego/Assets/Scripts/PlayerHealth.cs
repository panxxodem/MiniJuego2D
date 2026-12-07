using UnityEngine;

// Sistema de salud: vida, vidas, reaparicion en checkpoint y game over
public class PlayerHealth : MonoBehaviour
{
    public int vidaMaxima = 3;
    public int vidas = 3;
    public float tiempoInvulnerable = 1f;
    public AudioClip sonidoDanio;
    public UIManager ui;

    int vida;
    float timer;
    Vector3 puntoRespawn;
    Rigidbody2D rb;
    AudioSource audioSource;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        vida = vidaMaxima;
        puntoRespawn = transform.position;   // el inicio es el primer checkpoint
        ui.Actualizar(vida, vidas);
    }

    void Update()
    {
        if (timer > 0) timer -= Time.deltaTime;
    }

    public void RecibirDanio(int cantidad)
    {
        if (timer > 0) return;   // invulnerable un momento despues de un golpe
        timer = tiempoInvulnerable;
        vida -= cantidad;
        if (sonidoDanio != null) audioSource.PlayOneShot(sonidoDanio);

        if (vida <= 0) Morir();
        else ui.Actualizar(vida, vidas);
    }

    public void Morir()
    {
        vidas--;
        if (vidas <= 0)
        {
            ui.Actualizar(0, 0);
            ui.MostrarGameOver();
            return;
        }
        Reaparecer();
    }

    void Reaparecer()
    {
        transform.position = puntoRespawn;
        rb.linearVelocity = Vector2.zero;
        vida = vidaMaxima;
        ui.Actualizar(vida, vidas);
    }

    public void CambiarCheckpoint(Vector3 posicion)
    {
        puntoRespawn = posicion;
    }
}
