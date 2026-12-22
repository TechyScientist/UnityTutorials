using UnityEngine;
using UnityEngine.InputSystem;

public class FlyBehaviour : MonoBehaviour {

    private float velocity = 1.5f;
    private float rotationSpeed = 10f;
    private Rigidbody2D body;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        body = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update() {
        if(Mouse.current.leftButton.wasPressedThisFrame) {
            body.linearVelocity = Vector2.up * velocity;
        }
    }

    void FixedUpdate() {
        transform.rotation = Quaternion.Euler(0, 0, body.linearVelocityY * rotationSpeed);
    }
}
