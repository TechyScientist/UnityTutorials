using UnityEngine;

public class Obstacle : MonoBehaviour {
    public float minSize = 0.5f, maxSize = 2.0f;
    public float minSpeed = 50f, maxSpeed = 150f;

    private float spinSpeed = 10f;
    private Rigidbody2D body;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        body = GetComponent<Rigidbody2D>();
        float size = Random.Range(minSize, maxSize),
            speed = Random.Range(minSpeed, maxSpeed) / size,
            spin = Random.Range(-spinSpeed, spinSpeed);
        Vector2 direction = Random.insideUnitCircle;
        transform.localScale = new Vector3(size, size, 1);
        body.AddForce(direction * speed);
        body.AddTorque(spin);
    }

    // Update is called once per frame
    void Update() {
        
    }
}
