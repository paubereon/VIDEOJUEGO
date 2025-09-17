using UnityEngine;

public class ChunMovement : MonoBehaviour
{
    public float Speed = 5f;
    public float JumpForce = 10f;

    private Rigidbody2D Rigidbody2D;
    private float Horizontal;

    void Start()
    {
        Rigidbody2D = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        Horizontal = Input.GetAxisRaw("Horizontal");

        // Detectar salto con la tecla W o el botón "Jump" del Input Manager
        if (Input.GetKeyDown(KeyCode.W) || Input.GetButtonDown("Jump"))
        {
            Jump();
        }
    }

    private void FixedUpdate()
    {
        // Movimiento horizontal
        Rigidbody2D.velocity = new Vector2(Horizontal * Speed, Rigidbody2D.velocity.y);
    }

    private void Jump()
    {
        // Resetear velocidad Y antes de aplicar salto (opcional pero recomendado)
        Rigidbody2D.velocity = new Vector2(Rigidbody2D.velocity.x, 0);
        Rigidbody2D.AddForce(Vector2.up * JumpForce, ForceMode2D.Impulse);
    }
}

