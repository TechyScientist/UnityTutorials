using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour {

    public float speed = 0;
    public TextMeshProUGUI scoreboard;
    public GameObject collectables;
    public GameObject winText;
    public GameObject lossText;

    private Rigidbody body;
    private float movementX, movementY;
    private int score = 0, collectableCount;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        winText.SetActive(false);
        lossText.SetActive(false);
        body = GetComponent<Rigidbody>();
        collectableCount = collectables.transform.childCount;
        UpdateScoreText();
    }

    void FixedUpdate() {
        Vector3 movement = new Vector3(movementX, 0f, movementY);
        body.AddForce(movement * speed);
    }

    void OnTriggerEnter(Collider other) {

        if(other.CompareTag("Enemy")) {
            Destroy(gameObject);
            lossText.SetActive(true);
        }

        else if(other.gameObject.CompareTag("Collectable")) {
            score++;
            UpdateScoreText();
            other.gameObject.SetActive(false);
        }
    }

    void OnMove(InputValue movementValue) {
        Vector2 movement = movementValue.Get<Vector2>();
        movementX = movement.x;
        movementY = movement.y;
    }

    void UpdateScoreText() {
        scoreboard.text = "Score: " + score.ToString() + " / " + collectableCount.ToString();
        if(score == collectableCount) {
            Destroy(GameObject.FindGameObjectWithTag("Enemy"));
            transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
            winText.SetActive(true);
        }
    }
}
