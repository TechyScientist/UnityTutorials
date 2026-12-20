using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour {

    public float thrust = 1f;
    public float maxSpeed = 5f;
    public float scoreMultiplier = 10f;
    public GameObject booster;
    public GameObject explosion;
    public GameObject walls;
    public UIDocument ui;

    private Rigidbody2D body;
    private float time = 0f;
    private float score = 0f;
    private Label scoreLabel;
    private Button restart;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        body = GetComponent<Rigidbody2D>();
        booster.SetActive(false);
        scoreLabel = ui.rootVisualElement.Q<Label>("ScoreLabel");
        restart = ui.rootVisualElement.Q<Button>("RestartButton");
        restart.style.display = DisplayStyle.None;
        restart.clicked += ReloadScene;
    }

    // Update is called once per frame
    void Update() {
        time += Time.deltaTime;
        score = Mathf.FloorToInt(time * scoreMultiplier);
        scoreLabel.text = "Score: " + score.ToString();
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
            Instantiate(explosion, transform.position, transform.rotation);
            Destroy(gameObject);
            Destroy(walls);
            restart.style.display = DisplayStyle.Flex;
        }
    }

    void ReloadScene() {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
