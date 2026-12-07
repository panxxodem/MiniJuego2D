using UnityEngine;

// Punto B del nivel
public class Meta : MonoBehaviour
{
    public UIManager ui;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) ui.MostrarVictoria();
    }
}
