using UnityEngine;

public class PipeSpawner : MonoBehaviour {

    public float maxTime = 1.5f;
    public float heightRange = 0.45f;
    public GameObject pipe;

    private float timer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        SpawnPipe();
    }

    // Update is called once per frame
    void Update() {
        if(timer > maxTime) {
            timer = 0;
            SpawnPipe();
        }

        timer += Time.deltaTime;
    }

    void SpawnPipe() {
        Vector3 spawnPosition = new Vector3(0, Random.Range(-heightRange, heightRange));
        GameObject pipe = Instantiate(this.pipe, transform.position + spawnPosition, Quaternion.identity);
        Destroy(pipe, 10f);
    }
}
