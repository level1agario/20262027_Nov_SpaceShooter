using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public sealed class EnemyShot : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float length = 5f;

    private bool consumed;

    private void Start()
    {
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.down * speed;
        Destroy(gameObject, length);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (consumed)
            return;

        PlayerLives player = other.GetComponentInParent<PlayerLives>();
        if (player == null)
            return;

        consumed = true;
        player.GetShot();
        Destroy(gameObject);
    }
}