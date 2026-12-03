using UnityEngine;

public class BallBehaviour : MonoBehaviour
{
float speed = 5f;
UnityEngine.Vector3 direction;
bool isPlaying = true;


void Start()
{
      direction = UnityEngine.Vector3.right;
}

    // Update is called once per frame
void Update()
    {
      if (isPlaying)
      {
       transform.localPosition += direction * speed * Time.deltaTime;
      }
      if (Input.GetKey(KeyCode.Space))
        {
          UnityEngine.SceneManagement.SceneManager.LoadScene("Mainlevel");
        }
    }

void OnCollisionEnter2D(Collision2D collision)
  {
    if (isPlaying)
    {
        switch (collision.gameObject.name)
      {
        case "LeftWall":
        direction = UnityEngine.Vector3.right;
        break;

       case "RightWall":
       direction = UnityEngine.Vector3.left;
       break;

       case "LoseZone":
       Debug.Log("You Lose");
       isPlaying = false;
       break;
     } 
   }
  }
}

