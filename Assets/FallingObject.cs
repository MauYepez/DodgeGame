using UnityEngine;

public class FallingObject : MonoBehaviour
{
    float fallSpeed;

    // variables for speed range
    float minSpeed= 4f;
    float maxSpeed= 10f;

    float destroyY = -5f;
    void Start()
    {
        fallSpeed= Random.Range(minSpeed, maxSpeed);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.down * fallSpeed * Time.deltaTime; 
        if(transform.position.y < destroyY)
        {
            Destroy(gameObject);
        }
    }
}
