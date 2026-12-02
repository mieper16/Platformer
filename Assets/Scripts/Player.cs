using Unity.VisualScripting;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float movespeed = 5f;
    public float jumpforce = 10f;
    private Rigidbody2D rb;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float moveinput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(moveinput * movespeed, rb.linearVelocity.y);

        if (Input.GetKeyDown(KeyCode.Pause));
    }
}
