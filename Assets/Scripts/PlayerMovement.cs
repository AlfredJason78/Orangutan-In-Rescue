using UnityEngine;

// Controls: A/D to move, W to jump, Space to spray water, Up/Down arrows to aim the hose up or down.
public class PlayerMovement : MonoBehaviour
{
    [Header("Moving")]
    public float moveSpeed = 4.5f;
    public float jumpForce = 14f;
    public float maxFallSpeed = 18f;
    public float coyoteTime = 0.1f;      // you can still jump a moment after walking off a ledge
    public float jumpBufferTime = 0.12f; // pressing jump just before landing still counts

    [Header("Ground Check")]
    public Transform groundCheck;
    public Vector2 groundCheckSize = new Vector2(0.45f, 0.1f);
    public LayerMask groundLayer;

    [Header("Hose")]
    public WaterSprayer waterSprayer;
    public float aimSpeed = 90f;      // how fast the arrow keys turn the hose (degrees per second)
    public float minAimAngle = -45f;
    public float maxAimAngle = 75f;

    Rigidbody2D rb;
    SpriteRenderer spriteRenderer;
    CapsuleCollider2D body;
    float horizontalInput;
    int facing = 1; // 1 = right, -1 = left
    float aimAngle; // 0 = straight ahead
    Vector3 hoseStartPosition;
    float bodyOffsetX;
    float lastGroundedTime = -10f;
    float lastJumpPressTime = -10f;
    bool isDead;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        body = GetComponent<CapsuleCollider2D>();
        rb.freezeRotation = true;
        hoseStartPosition = waterSprayer.hosePoint.localPosition;
        bodyOffsetX = body.offset.x;
    }

    void Update()
    {
        // no moving while the game is paused or while dying
        if (GameManager.isPaused || isDead)
        {
            horizontalInput = 0;
            waterSprayer.isSpraying = false;
            return;
        }

        horizontalInput = 0;
        if (Input.GetKey(KeyCode.A)) horizontalInput -= 1;
        if (Input.GetKey(KeyCode.D)) horizontalInput += 1;

        if (horizontalInput < 0) facing = -1;
        if (horizontalInput > 0) facing = 1;
        spriteRenderer.flipX = facing == -1;
        body.offset = new Vector2(bodyOffsetX * facing, body.offset.y);

        // move the hose to the other side when facing left
        Vector3 hosePos = hoseStartPosition;
        hosePos.x = hosePos.x * facing;
        waterSprayer.hosePoint.localPosition = hosePos;

        // jumping
        if (Input.GetKeyDown(KeyCode.W)) lastJumpPressTime = Time.time;

        bool canJump = Time.time - lastGroundedTime <= coyoteTime;
        bool wantsToJump = Time.time - lastJumpPressTime <= jumpBufferTime;
        if (canJump && wantsToJump)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            lastGroundedTime = -10f;
            lastJumpPressTime = -10f;
            GameManager.instance.PlayerJumped();
        }

        // letting go of W early makes a smaller jump
        if (Input.GetKeyUp(KeyCode.W) && rb.linearVelocity.y > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
        }

        // the hose points straight ahead, hold the Up arrow to aim higher and the Down arrow to aim lower
        if (Input.GetKey(KeyCode.UpArrow)) aimAngle += aimSpeed * Time.deltaTime;
        if (Input.GetKey(KeyCode.DownArrow)) aimAngle -= aimSpeed * Time.deltaTime;
        aimAngle = Mathf.Clamp(aimAngle, minAimAngle, maxAimAngle);
        float radians = aimAngle * Mathf.Deg2Rad;
        waterSprayer.aimDirection = new Vector2(facing * Mathf.Cos(radians), Mathf.Sin(radians));

        waterSprayer.isSpraying = Input.GetKey(KeyCode.Space);
    }

    void FixedUpdate()
    {
        // only count the ground when we're not still flying up from a jump
        bool onGround = Physics2D.OverlapBox(groundCheck.position, groundCheckSize, 0, groundLayer);
        if (onGround && rb.linearVelocity.y <= 0.1f) lastGroundedTime = Time.time;

        float fallSpeed = Mathf.Max(rb.linearVelocity.y, -maxFallSpeed);
        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, fallSpeed);
    }

    // called by spikes and by falling off the map
    public void Die()
    {
        if (isDead) return;
        isDead = true;
        waterSprayer.isSpraying = false;
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;
        spriteRenderer.color = new Color(1f, 0.4f, 0.4f);
        GameManager.instance.PlayerDied();
    }

    public void Respawn(Vector3 position)
    {
        transform.position = position;
        rb.simulated = true;
        rb.linearVelocity = Vector2.zero;
        spriteRenderer.color = Color.white;
        aimAngle = 0;
        isDead = false;
    }

    // shows the ground check box in the scene view
    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(groundCheck.position, groundCheckSize);
    }
}
