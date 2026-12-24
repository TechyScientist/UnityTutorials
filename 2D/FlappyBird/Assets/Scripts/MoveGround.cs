using UnityEngine;

public class MoveGround : MonoBehaviour {

    public float speed = 1f;
    public float width = 6f;

    private SpriteRenderer renderer;
    private Vector2 startSize;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        renderer = GetComponent<SpriteRenderer>();
        startSize = new Vector2(renderer.size.x, renderer.size.y);
    }

    // Update is called once per frame
    void Update() {
        renderer.size = new Vector2(renderer.size.x + speed * Time.deltaTime, renderer.size.y);

        if(renderer.size.x > width) {
            renderer.size = startSize;
       } 
    }
}
