using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed = 6f;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float fireRate = 0.2f;
    [SerializeField] private float padding = 0.5f; 
    [SerializeField] private AudioClip shootSound;
    private AudioSource audioSource;

    private float nextFireTime = 0f;
    private Vector2 minBounds;
    private Vector2 maxBounds;

    void Start()
    {
        Camera cam = Camera.main;
        minBounds = cam.ViewportToWorldPoint(new Vector3(0f, 0f, 0f));   // (1)
        maxBounds = cam.ViewportToWorldPoint(new Vector3(1f, 1f, 0f));   // (2)

        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        Vector2 input = ReadInput();
        Move(input);
        Shoot();
    }

    private Vector2 ReadInput()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return Vector2.zero;

        bool right = kb.dKey.isPressed; // D
        bool left = kb.aKey.isPressed;  // Q
        float x = (right ? 1f : 0f) - (left ? 1f : 0f);

        bool up = kb.wKey.isPressed; // Z
        bool down = kb.sKey.isPressed;  // S
        float y = (up ? 1f : 0f) - (down ? 1f : 0f);

        return new Vector2(x, y).normalized;
    }

    private void Move(Vector2 input)
    {
        Vector3 move = (Vector3)input * speed * Time.deltaTime;
        Vector3 pos = transform.position + move;

        pos.x = Mathf.Clamp(pos.x, minBounds.x + padding, maxBounds.x - padding);       // (3)
        pos.y = Mathf.Clamp(pos.y, minBounds.y + padding, maxBounds.y - padding);        // (4)
        transform.position = pos;
    }

    private void Shoot()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        if (kb.spaceKey.isPressed && Time.time >= nextFireTime)
        {
            Instantiate(bulletPrefab, transform.position, Quaternion.identity);
            audioSource.PlayOneShot(shootSound);
            nextFireTime = Time.time + fireRate;
        }
    }
}