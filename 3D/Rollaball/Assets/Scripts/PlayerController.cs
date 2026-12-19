using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour {

    public float speed = 0;

    private Rigidbody body;
    private float movementX, movementY;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        body = GetComponent<Rigidbody>();
    }

    void FixedUpdate() {
        Vector3 movement = new Vector3(movementX, 0f, movementY);
        body.AddForce(movement * speed);
    }

    void OnTriggerEnter(Collider other) {
        if(other.gameObject.CompareTag("Collectable")) {
            other.gameObject.SetActive(false);
        }
    }

    void OnMove(InputValue movementValue) {
        Vector2 movement = movementValue.Get<Vector2>();
        movementX = movement.x;
        movementY = movement.y;
    }
}
