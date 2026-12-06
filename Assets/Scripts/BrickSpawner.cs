using UnityEngine;

public class BrickSpawner : MonoBehaviour
{
    public Vector2 offset;
    public Vector2Int size;
    public GameObject brickPrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void Awake()
    {
        for (int a = 0; a < size.x; a++)
        {
            for (int i = 0; i < size.y; i++)
            {
                GameObject newBrick = Instantiate(brickPrefab, transform);
                newBrick.transform.position = transform.position + new UnityEngine.Vector3(a*offset.x,i*offset.y, 0);
            }
        }
    }
}
