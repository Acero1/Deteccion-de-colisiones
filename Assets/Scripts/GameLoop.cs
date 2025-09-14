using UnityEngine;

public class GameLoop : MonoBehaviour
{
    public Sprite[] frames; // Los 8 sprites
    public float frameRate = 0.1f; // Velocidad de animación
    private SpriteRenderer spriteRenderer;
    private int currentFrame;
    private float timer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        currentFrame = 0;
        timer = 0f;
    }

    void Update()
    {
        // 🎮 Bucle de videojuego (se ejecuta siempre)
        timer += Time.deltaTime;

        // Cambiar sprite cada cierto tiempo
        if (timer >= frameRate)
        {
            currentFrame = (currentFrame + 1) % frames.Length;
            spriteRenderer.sprite = frames[currentFrame];
            timer = 0f;
        }

        // Ejemplo extra de interacción: mover con flechas
        float moveX = Input.GetAxis("Horizontal") * 5f * Time.deltaTime;
        float moveY = Input.GetAxis("Vertical") * 5f * Time.deltaTime;
        transform.Translate(new Vector3(moveX, moveY, 0));
    }
}
