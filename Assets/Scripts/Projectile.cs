using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 12f;
    public float lifetime = 1.8f;
    public int damage = 1;
    Vector2 direction = Vector2.right;
    float age;

    public void SetDirection(Vector2 dir) { direction = dir.normalized; }
    void Update()
    {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);
        age += Time.deltaTime;
        if (age >= lifetime) Destroy(gameObject);
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        EnemyHealth enemy = other.GetComponent<EnemyHealth>();
        if (enemy != null) enemy.TakeDamage(damage);
        if (!other.CompareTag("Player")) Destroy(gameObject);
    }
}
