using UnityEngine;

public class FlyingLink : MonoBehaviour
{
    private Rigidbody2D _rbPlayer;
    [SerializeField] private GameManagerScript gameManagerScript;
    
    void Start()
    {
        _rbPlayer = GetComponent<Rigidbody2D>();

    }

    void FixedUpdate()
    {

        if (Input.GetKey(KeyCode.Space))
        {
            _rbPlayer.linearVelocity = new Vector2(0f, 4f);
        }


    }

    private void OnCollisionEnter2D(Collision2D colliderInfo)
    {
        gameManagerScript.EndGame();
    }
}
