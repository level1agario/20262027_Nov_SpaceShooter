using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float speed = -10f;
    [SerializeField] private float lifeTime = 10f;

    [SerializeField] private EnemyShot projectile;
    [SerializeField] private Transform shotPoint;
    [SerializeField, Min(0.1f)] private float shotInterval = 1.5f;

    [SerializeField] private Coin coinPrefab;

    private bool defeated;

    private void Start()
    {
        Destroy(gameObject, lifeTime);
        InvokeRepeating(nameof(Shot), shotInterval, shotInterval);
    }

    private void Update()
    {
        transform.position += Vector3.up * speed * Time.deltaTime;
    }

    private void Shot()
    {
        Instantiate(projectile, shotPoint.position, Quaternion.identity);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (defeated || other.GetComponentInParent<Shot>() == null)
            return;

        defeated = true;
        GameAudio.PlayEnemyDestroyed();
        Instantiate(coinPrefab, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}