using TMPro;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[NoAutoStaticsCleanup]
public class Score : MonoBehaviour {

    public static Score instance;
    public TextMeshProUGUI playerScore, bestScore;

    private int score = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake() {
        if(instance == null) instance = this; 
    }

    void Start() {
        playerScore.text = score.ToString();
        bestScore.text = PlayerPrefs.GetInt("BestScore", 0).ToString();
        UpdateBestScore();
    }

    // Update is called once per frame
    void Update() {
        
    }

    void UpdateBestScore() {
        if(score > PlayerPrefs.GetInt("BestScore", 0)) {
            PlayerPrefs.SetInt("BestScore", score);
            bestScore.text = score.ToString();
        }
    }

    public void UpdateScore() {
        score++;
        playerScore.text = score.ToString();
        UpdateBestScore();
    }
}
