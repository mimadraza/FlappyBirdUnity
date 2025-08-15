using UnityEngine;

public class BirdScript : MonoBehaviour
{
    public Rigidbody2D myRigidbody2D;

    public SpriteRenderer spriteRenderer;
    public Sprite flapDownDefault;
    public Sprite flapUp;
    public Sprite flapDown;
    public float flapStrength;
    public LogicScript logic;
    public bool isalive = true;
    private float flapInterval = 0.2f; // seconds between flaps
    private float flapTimer = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isalive)
        {
            myRigidbody2D.linearVelocity = Vector2.up * flapStrength;
        }

        flapTimer += Time.deltaTime;

       if (flapTimer >= flapInterval)
        {
            flapTimer = 0f;
            flap();
        }

    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
       logic.endgameScreen();
       isalive = false;
    }

    public void flap()
    {
        if (spriteRenderer.sprite == flapDown)
        {
            spriteRenderer.sprite = flapUp;
        }
        else
        {
            spriteRenderer.sprite = flapDown;
        }
    }
}
