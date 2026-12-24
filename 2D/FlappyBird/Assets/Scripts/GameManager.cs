using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[NoAutoStaticsCleanup]
public class GameManager : MonoBehaviour {

    public static GameManager instance;
    public GameObject canvas;

    void Awake() {
        if(instance == null) instance = this;
        Time.timeScale = 1f;
    }

    public void GameOver() {
        canvas.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Restart() {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
