using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class PlayerController2D : MonoBehaviour
{
    [Header("Movimento")]
    public float walkSpeed = 5.2f;
    public float runMultiplier = 1.65f;
    public float jumpForce = 12.2f;
    public float coyoteTime = 0.16f;
    public float jumpBufferTime = 0.16f;
    public int extraAirJumps = 1;
    public float fireCooldown = 0.28f;
    public Sprite projectileSprite;
    public float climbSpeed = 3.2f;
    public LayerMask groundLayer;
    public Transform groundCheck;
    public float groundRadius = .2f;

    [Header("Áudio e animação")]
    public AudioSource audioSource;
    public AudioClip jumpClip, hurtClip;
    public Animator animator;

    Rigidbody2D rb;
    Collider2D bodyCollider;
    SpriteRenderer sprite;
    float horizontal, vertical, touchVertical;
    bool grounded, invulnerable, dead, onLadder, climbing, runTouch;
    float lastGroundedTime, jumpPressedTime = -10f, nextFireTime;
    int airJumpsRemaining;
    float originalGravity;
    Vector3 spawnPoint;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();
        sprite = GetComponent<SpriteRenderer>();
        spawnPoint = transform.position;
        originalGravity = rb.gravityScale;
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.freezeRotation = true;
        if (!animator) animator = GetComponent<Animator>();
    }

    void Update()
    {
        // Leitura direta de teclas: não depende dos eixos configurados no Input Manager.
        float keyboard = 0f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) keyboard -= 1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) keyboard += 1f;
        horizontal = Mathf.Abs(keyboard) > 0.01f ? keyboard : 0f;

        float keyVertical = 0f;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) keyVertical += 1f;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) keyVertical -= 1f;
        vertical = Mathf.Abs(keyVertical) > 0.01f ? keyVertical : touchVertical;

        bool run = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift) || runTouch;
        grounded = CheckGrounded();
        if (grounded) { lastGroundedTime = Time.time; airJumpsRemaining = extraAirJumps; }
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
            jumpPressedTime = Time.time;
        if (Input.GetKeyDown(KeyCode.J) || Input.GetKeyDown(KeyCode.F))
            Shoot();

        if (onLadder && Mathf.Abs(vertical) > 0.1f) climbing = true;
        if (!onLadder) climbing = false;

        if (!climbing && Time.time - jumpPressedTime <= jumpBufferTime)
        {
            if (grounded || Time.time - lastGroundedTime <= coyoteTime) { Jump(); jumpPressedTime = -10f; }
            else if (airJumpsRemaining > 0) { Jump(); airJumpsRemaining--; jumpPressedTime = -10f; }
        }

        if (horizontal != 0 && !dead && sprite != null)
            sprite.flipX = horizontal < 0;

        if (animator)
        {
            animator.SetFloat("Speed", Mathf.Abs(horizontal) * (run ? 2f : 1f));
            animator.SetBool("Grounded", grounded);
            animator.SetBool("Climbing", climbing);
            animator.SetFloat("VerticalSpeed", rb.velocity.y);
            animator.SetBool("Hurt", invulnerable);
        }
    }

    bool CheckGrounded()
    {
        if (rb == null || bodyCollider == null) return false;
        var filter = new ContactFilter2D();
        filter.useTriggers = false;
        filter.useLayerMask = true;
        filter.layerMask = groundLayer.value == 0 ? Physics2D.DefaultRaycastLayers : groundLayer;
        RaycastHit2D[] hits = new RaycastHit2D[8];
        return rb.Cast(Vector2.down, filter, hits, 0.12f) > 0;
    }

    void FixedUpdate()
    {
        if (dead) return;
        bool run = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift) || runTouch;
        float speed = walkSpeed * (run ? runMultiplier : 1f);
        if (climbing)
        {
            rb.gravityScale = 0f;
            rb.velocity = new Vector2(horizontal * walkSpeed * 0.65f, vertical * climbSpeed);
        }
        else
        {
            rb.gravityScale = originalGravity;
            rb.velocity = new Vector2(horizontal * speed, rb.velocity.y);
            if (grounded && rb.velocity.y < 0f)
                rb.velocity = new Vector2(rb.velocity.x, 0f);
        }
    }

    public void SetMove(float value) { horizontal = value; }
    public void SetClimb(float value) { touchVertical = value; if (Mathf.Abs(value) > .1f && onLadder) climbing = true; }
    public void SetRun(bool value) { runTouch = value; }

    public void Jump()
    {
        if (dead || climbing) return;
        rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        if (audioSource && jumpClip) audioSource.PlayOneShot(jumpClip);
    }

    public void Shoot()
    {
        if (dead || Time.time < nextFireTime) return;
        nextFireTime = Time.time + fireCooldown;
        Vector2 dir = (sprite != null && sprite.flipX) ? Vector2.left : Vector2.right;
        GameObject shot = new GameObject("Disparo do jogador");
        shot.transform.position = transform.position + (Vector3)(dir * 0.48f);
        var srShot = shot.AddComponent<SpriteRenderer>();
        srShot.sprite = projectileSprite;
        srShot.color = new Color(1f, .92f, .35f, 1f);
        srShot.sortingOrder = 5;
        shot.transform.localScale = new Vector3(.28f, .28f, 1f);
        var col = shot.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = .35f;
        var body = shot.AddComponent<Rigidbody2D>();
        body.gravityScale = 0f;
        body.bodyType = RigidbodyType2D.Kinematic;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        var projectile = shot.AddComponent<Projectile>();
        projectile.SetDirection(dir);
    }

    void OnTriggerEnter2D(Collider2D other) { if (other.CompareTag("Ladder")) onLadder = true; }
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Ladder"))
        {
            onLadder = false;
            climbing = false;
            rb.gravityScale = originalGravity;
        }
    }

    public void TakeDamage()
    {
        if (invulnerable || dead || GameManager.Instance == null) return;
        GameManager.Instance.LoseLife();
        if (audioSource && hurtClip) audioSource.PlayOneShot(hurtClip);
        if (GameManager.Instance.lives <= 0)
        {
            dead = true;
            rb.velocity = Vector2.zero;
            return;
        }
        StartCoroutine(RespawnAfterHit());
    }

    IEnumerator RespawnAfterHit()
    {
        invulnerable = true;
        dead = true;
        rb.velocity = Vector2.zero;
        if (sprite) sprite.color = new Color(1f, .65f, .65f, 1f);
        yield return new WaitForSeconds(.25f);
        transform.position = spawnPoint;
        rb.velocity = Vector2.zero;
        dead = false;
        float elapsed = 0f;
        while (elapsed < 1.35f)
        {
            if (sprite) sprite.enabled = Mathf.FloorToInt(elapsed * 12f) % 2 == 0;
            elapsed += Time.deltaTime;
            yield return null;
        }
        if (sprite) { sprite.enabled = true; sprite.color = Color.white; }
        invulnerable = false;
    }
}
