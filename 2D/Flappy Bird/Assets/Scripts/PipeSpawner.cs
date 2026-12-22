using UnityEngine;

public class PipeSpawner : MonoBehaviour {

    private float maxTime = 1.5f;
    private float heightRange = 0.45f;
    private float timer;

    public GameObject pipe;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
       SpawnPipe(); 
    }

    // Update is called once per frame
    void Update() {
        if(timer > maxTime) {
            SpawnPipe();
            timer = 0;
        }
        timer += Time.deltaTime;
    }

    void SpawnPipe() {
        Vector3 spawnPosition = transform.position + new Vector3(0, Random.Range(-heightRange, heightRange));
        GameObject pipe = Instantiate(this.pipe, spawnPosition, Quaternion.identity);
        Destroy(pipe, 10f);
    }
}
