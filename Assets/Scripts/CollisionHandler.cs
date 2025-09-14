using UnityEngine;

public class CollisionHandler : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Colisión detectada con: " + collision.gameObject.name);

        // Ejemplo: si el objeto choca con una pared, detener movimiento
        if (collision.gameObject.tag == "Pared")
        {
            // Rebote sencillo: mover un poco al personaje hacia atrás
            transform.Translate(-collision.contacts[0].normal * 0.1f);
        }
    }
}
