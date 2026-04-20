using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class TopDownPlayerController : MonoBehaviour
{
    [SerializeField]
    private float moveSpeed = 6.5f;

    [SerializeField]
    private float flipDeadzone = 0.12f;

    private SpriteRenderer spriteRenderer;

    public float MoveSpeed
    {
        get => moveSpeed;
        set => moveSpeed = Mathf.Max(0f, value);
    }

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        Vector2 moveInput = InputHandler.GetMoveInput();
        Vector3 movement = new Vector3(moveInput.x, moveInput.y, 0f) * (moveSpeed * Time.deltaTime);
        transform.position += movement;

        // Basculer le sprite selon la direction
        if (spriteRenderer != null && moveInput.x != 0f)
        {
            spriteRenderer.flipX = moveInput.x < -flipDeadzone;
        }
    }
}
