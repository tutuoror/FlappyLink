using UnityEngine;

public class SpawningPillar : MonoBehaviour
{
    private float _timer = 0.0f;
    [SerializeField] private float spawnRate = 2.0f;
    [SerializeField] private GameObject pillarPrefab;
    [SerializeField] private float spawnOffsetY = 2.0f;
    void Update()
    {
        _timer += Time.deltaTime;
        if (_timer > spawnRate)
        {
            SpawnPillar();
            _timer = 0.0f;
        }
    }

    private void SpawnPillar()
    {
        float lowestPosition = transform.position.y - spawnOffsetY;
        float highestPosition = transform.position.y + spawnOffsetY; 
        Vector3 pillarPosition = new Vector3(transform.position.x, Random.Range(lowestPosition, highestPosition), 0.0f);
        
        Instantiate(pillarPrefab, pillarPosition, transform.rotation);
    }

}
