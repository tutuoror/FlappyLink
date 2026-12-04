using UnityEngine;

public class MovingPillar : MonoBehaviour
{
    [SerializeField] private float destroy = -9.0f;
    [SerializeField] private float moveSpeed = 5.0f;
    void Start()
    {
        
    }

    
    void Update()
    {
        transform.position += Vector3.left * (moveSpeed * Time.deltaTime);
        if (transform.position.x < destroy)
        {
            Destroy(gameObject);
        }
    }
}
