using UnityEngine;

public class PlayerBehaviour : MonoBehaviour
{
 float speed = 10f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
if ((Input.GetKey(KeyCode.LeftArrow) && gameObject.name == "Player") || (Input.GetKey(KeyCode.A) && gameObject.name == "Player"))
{
transform.localPosition += UnityEngine.Vector3.left * speed * Time.deltaTime;
} else if ((Input.GetKey(KeyCode.RightArrow) && gameObject.name ==
"Bat")|| (Input.GetKey(KeyCode.D) && gameObject.name == "Player"))
 {
transform.localPosition += Vector3.right * speed * Time.deltaTime;
}
}
}
