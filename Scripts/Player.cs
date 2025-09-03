using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using System.IO.Ports;

public class Player : MonoBehaviour
{

private float velocity;
//private Rigidbody2D rb;
private SpriteRenderer spriteRenderer;
public float gravity = -9.8f;
[SerializeField] private float strength = 5f;
public Sprite[] sprites;
public float animationTime = 0.15f;
private int spriteIndex;
private float animationTimer;
private Transform transform;
private SerialPort sp = new SerialPort("COM5", 9600);


    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    } 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteIndex = 0;
        transform = GetComponent<Transform>();
        velocity = 0f;
        animationTimer = animationTime;
        //InvokeRepeating(nameof(AnimateSprite),0.5f,0.5f);
        sp.Open();
        sp.ReadTimeout = 1;


    }

    private void AnimateSprite() {
        spriteIndex++;
    } 
    // Update is called once per frame
    void Update()
    {
        // movement simulating physics
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            velocity = strength;
        }
        if (sp.IsOpen) {
            try
            {
                if (sp.ReadByte() == 1) {
                    Debug.Log(sp.ReadByte());
                    velocity = strength;
                }
            }
            catch (System.Exception) {
                //Debug.Log("Oh no");
            }
        }
        velocity += gravity * Time.deltaTime;
        transform.position += new Vector3(0,velocity,0)*Time.deltaTime;
        if (Time.timeScale != 0) transform.rotation = Quaternion.Euler(0,0,velocity*4);

        // simulating animation
        animationTimer -= Time.deltaTime;
        if(animationTimer <= 0) {
            spriteIndex ++;
            if (spriteIndex >= sprites.Length) {
                spriteIndex = 0;
            }
            spriteRenderer.sprite = sprites[spriteIndex];
            animationTimer = animationTime;
        }
        
        //if (Mouse.current.leftButton.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame) {}
    }

    private void OnTriggerEnter2D(Collider2D other) //most people call it other cause it is the other collider you have ran into 
    {
        Debug.Log("I collided");
        if (other.gameObject.tag == "Obstacle") { //Not the best method as it is costly but for now as it is a simple game it is ok.
            GameManager.instance.GameOver();
        }
        else if (other.gameObject.tag == "Scoring") {
            //FindObjectOfType<GameManager>().IncreaseScore();
            GameManager.instance.IncreaseScore();
        }
    }

}
