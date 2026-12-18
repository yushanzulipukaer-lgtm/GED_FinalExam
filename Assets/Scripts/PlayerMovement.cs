using System.Collections;
using System.Collections.Generic;
using UnityEditor.ShaderGraph.Internal;
using UnityEditor.ShaderGraph.Serialization;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private float horizontalInput;
    private float verticalInput;
    private Rigidbody2D rb;
    [SerializeField] private float moveSpeed = 8;

    private float speedMultiplier = 1f;
    private float speedCache = 1f;
    private bool isDirty = true;
    void Start()
    {
        rb= GetComponent<Rigidbody2D>();
    }
    // Update is called once per frame
    void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");
        if(Input.GetKeyDown(KeyCode.K))
            SetSpeedMultiplier(2f);
        if(Input.GetKeyDown(KeyCode.L))
            SetSpeedMultiplier(1f);
    }
    private void FixedUpdate()
    {
        rb.velocity = new Vector2(horizontalInput * GetMoveSpeed(), verticalInput * GetMoveSpeed());
    }

    public void SetSpeedMultiplier(float multiplier)
    {
        speedMultiplier = multiplier;
        isDirty = true;
    }
    public float GetMoveSpeed()
    {
        if(isDirty)
        {
            speedCache = speedMultiplier * moveSpeed;
            isDirty = false;
        }
        return speedCache;
    }
}
