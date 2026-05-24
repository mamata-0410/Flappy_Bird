using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(SpriteRenderer))]
public class Player : MonoBehaviour
{
	private SpriteRenderer spriteRenderer;
	private int spriteIndex;
    public Sprite[] sprites;
    private Vector3 direction;

    [SerializeField] private float gravity = -9.8f;
    [SerializeField] private float strength = 5f;
    
    private void Awake()
    {
		spriteRenderer = GetComponent<SpriteRenderer>();
	}

    private void Start()
    {
        InvokeRepeating(nameof(AnimateSprite), 0.15f, 0.15f);
    }

    private void OnEnable()
    {
        Vector3 position = transform.position;
        position.y = 0f;
        transform.position = position;
        direction = Vector3.zero;

    }

    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame ||
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            Jump();
        }

        if (Touchscreen.current != null &&
            Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            Jump();
        }

        direction.y += gravity * Time.deltaTime;
        transform.position += direction * Time.deltaTime;
    }

    void Jump()
    {
        direction = Vector3.up * strength;
    }
    private void AnimateSprite()
    {
        spriteIndex++;
        if (spriteIndex >= sprites.Length)
        {
            spriteIndex = 0;
        }
        spriteRenderer.sprite = sprites[spriteIndex];

    }
private void OnTriggerEnter2D(Collider2D other)
{
    Debug.Log("Triggered with: " + other.name);

    if (other.CompareTag("Obstacle"))
    {
        Debug.Log("Game Over!");
        FindAnyObjectByType<GameManager>().GameOver();
    }
    
    else if (other.CompareTag("scoring"))
    {
        FindAnyObjectByType<GameManager>().IncreaseScore();
    }
}
}
