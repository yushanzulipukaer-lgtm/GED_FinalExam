using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class AutoShooter : MonoBehaviour
{
    [SerializeField] private Projectile projectilePrefeb;
    [SerializeField] private Transform projectilePosition;
    [SerializeField] private float fireInterval = 1f;

    private float timer;

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= fireInterval)
        {
            Fire();

            timer = 0f;
        }
    }

    public void Fire()
    {
        Projectile projectile = Instantiate(projectilePrefeb,projectilePosition);
        Vector2 direction = new Vector3(transform.position.x + 10f,transform.position.y+10) - transform.position;

        projectile.Initialize(direction);
    }
}
