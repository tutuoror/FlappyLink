using TMPro;
using UnityEngine;

public class ScoreScript : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;
    private int _playerScore = 0;
    
    public void AddScore()
    {
        _playerScore++;
        scoreText.text = _playerScore.ToString();
        
    }
}
