using UnityEngine;
using TMPro; //Library for text mesh pro    

public class ScoreManager : MonoBehaviour
{

    // The Singleton pattern so that the manager can be accessed from any script
    public static ScoreManager Instance { get; private set; }

    [Header("UI Elements")]
    public TMP_Text scoreText; //  Link to our score text on the screen 

    private int currentScore = 0;

    private void Awake()
    {
        // Setting up a Singleton
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateScoreUI();
    }

    // We will call this method from the hoop
    public void AddScore(int pointsToAdd = 1)
    {
        currentScore += pointsToAdd;
        UpdateScoreUI();

    }

    private void UpdateScoreUI()
    {
        if(scoreText != null)
        {
            scoreText.text = "Score: " + currentScore; 
        }
    }
}
