using UnityEngine;

public class TriggerScore : MonoBehaviour
{
    private ScoreScript _scoreScript;
    
    void Start()
    {
        _scoreScript = GameObject.FindAnyObjectByType<ScoreScript>();
    }
    private void OnTriggerEnter2D(Collider2D colliderInfo)
    {
        _scoreScript.AddScore();
    }


}
