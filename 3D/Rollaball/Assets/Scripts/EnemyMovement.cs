using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour {

    public Transform player;

    private NavMeshAgent agent;
    private Transform body;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        agent = GetComponent<NavMeshAgent>();
        body = transform.GetChild(0);
        Debug.Log(body.gameObject.name);
    }

    void OnTriggerEnter(Collider other) {
        if(other.gameObject.CompareTag("Player")) {
            body.localScale = new Vector3(1, 2, 1);
        }
    }

    // Update is called once per frame
    void Update() {
        if(player != null) {
            agent.SetDestination(player.position);
        }
        else {
            agent.SetDestination(new Vector3(0, 0.5f * body.localScale.y, 0));
        }
    }
}
