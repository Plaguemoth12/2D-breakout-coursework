using UnityEngine;

public class BallSpawnerBehaviour : MonoBehaviour
{
    public BallBehaviour ball;
    BallBehaviour ballClone;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      SpawnBall();
    }

    // Update is called once per frame
    void Update()
    {
     if (Input.GetKeyDown(KeyCode.Space))
       {
         Destroy(ballClone.gameObject);
         SpawnBall();
       }
    }
    void SpawnBall()
     {
       ballClone = Instantiate(ball);
       ballClone.transform.position = transform.position;
       ballClone.gameObject.SetActive(true);
     }
}
