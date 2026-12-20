using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour {

    public float thrust = 1f;
    public float maxSpeed = 5f;
    public GameObject booster;

    private Rigidbody2D body;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        body = GetComponent<Rigidbody2D>();
        booster.SetActive(false);
    }

    // Update is called once per frame
    void Update() {
        if(Mouse.current.leftButton.wasPressedThisFrame) {
            booster.SetActive(true);
        }
        else if(Mouse.current.leftButton.wasReleasedThisFrame) {
            booster.SetActive(false);
        }

        if(Mouse.current.leftButton.isPressed) {
            Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
            Vector2 direction = (mousePosition - transform.position).normalized;
            transform.up = direction;
            body.AddForce(direction * thrust);
            if(body.linearVelocity.magnitude > maxSpeed) {
                body.linearVelocity = body.linearVelocity.normalized * maxSpeed;
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision) {
        if(collision.gameObject.CompareTag("Obstacle")) {
            Destroy(gameObject);
        }
    }
}
