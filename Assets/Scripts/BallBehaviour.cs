using UnityEngine;
using TMPro;

public class BallBehaviour : MonoBehaviour
{
float speed = 8f;
UnityEngine.Vector3 direction;
bool isPlaying = true;
private Rigidbody2D rb;


void Start()
{
 float launchAngle = UnityEngine.Random.Range(-20f, 20f); // degrees
  UnityEngine.Vector3 initialDirection = UnityEngine.Quaternion.Euler(0f, 0f, launchAngle) * UnityEngine.Vector3.down;
  rb.AddForce(initialDirection.normalized * speed, ForceMode2D.Impulse);
}

    // Update is called once per frame
void Update()
    {
      
    }

void OnCollisionEnter2D(Collision2D collision)
  {
    if (isPlaying)
    {
        switch (collision.gameObject.name)
      {
       case "LeftWall":
       case "RightWall":
       case "Bat":
       ContactPoint2D contact = collision.GetContact(0);
       float offset = contact.point.y - collision.transform.position.y;
       float batWidth = collision.collider.bounds.size.x / 2f;
       float normalizedOffset = offset / batWidth;
       float xDir = (collision.gameObject.name == "Bat") ? 1f : -1f;
       UnityEngine.Vector2 newDir = new UnityEngine.Vector2(xDir, normalizedOffset).normalized;
       break;

       case "LoseZone":
       Debug.Log("You Lose");
       StopBall();
       break;
     } 
     if (collision.gameObject.CompareTag("Brick"))
     {
      Destroy(collision.gameObject); 
     }
   }
  }

void Awake()
 {
  rb = GetComponent<Rigidbody2D>();
 }

private void StopBall()
   {
    isPlaying = false;
    rb.linearVelocity = Vector3.zero;
  }
}

