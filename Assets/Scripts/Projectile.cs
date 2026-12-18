using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed = 1.0f;
    [SerializeField] private float lifetime = 3.0f;
    private float timer = 0.0f;
    private Vector3 direction;
    void Update()
    {
        transform.position = direction * speed * Time.deltaTime;
        timer += Time.deltaTime;
        if(timer>=lifetime)
            Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Enemy"))
        {
            Destroy(gameObject);
        }
    }
    public void Initialize(Vector2 newDirection)
    {
        direction = newDirection.normalized;
        timer = 0f;
    }
}
