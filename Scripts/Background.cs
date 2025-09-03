using UnityEngine;

public class Background : MonoBehaviour
{
    private float startPos, length;
    public GameObject cam;
    public float parallaxSpeed = 0.5f; // Speed
    public float repeat = 5.74f;
    private Vector2 startSize;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = transform.position.x;
        length = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    // Update is called once per frame
    void Update()
    {
        float distance, movement;
        distance = parallaxSpeed*Time.deltaTime;
        movement = transform.position.x * -1;
        // reset the position when it has moves 
        if (movement >= repeat) { 
            transform.position= new Vector3(startPos,transform.position.y,transform.position.z);
        } 
        transform.position= new Vector3((transform.position.x - distance),transform.position.y,transform.position.z);


    }
}
