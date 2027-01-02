using UnityEngine;
using System.Collections; 
using UnityEngine.InputSystem;
using TMPro;
using System.Security.Cryptography;
using UnityEngine.SceneManagement;


public class Driver : MonoBehaviour
{
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float steerSpeed = 120f;
    [SerializeField] float boostSpeed = 10f;
    [SerializeField] float regularSpeed = 5f;
    [SerializeField] TMP_Text boostText;

    // Links the Health and Score UI text objects so we can display them on screen during gameplay
    [SerializeField] TMP_Text healthText;
    [SerializeField] TMP_Text scoreText;

    [SerializeField] float boosDuration = 4f;
    // This store the player health(5) and score(0)
    int health = 5;
    int score = 0;

    // Protects the player for 1 second after taking damage so health does not drop multiple times from a single crash
    bool isVunerbale = true;

    // Stores the car's SpriteRenderer so we can change the car's color when it takes damage
    SpriteRenderer colorChanger;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Boost"))
        {
            if (moveSpeed != boostSpeed)
            {
                // moveSpeed = boostSpeed;                
                // boostText.gameObject.SetActive(true);
                StartCoroutine(BoostTimer());
                Destroy(collision.gameObject);
            }
            
        }
    }

    // Reduces the player's health when colliding with an obstacle and stops health from going below 0
    void TakeDamage(int amount)
    {
        if (!isVunerbale)
        {
            return;
        }
        
        StartCoroutine(DamageColdown());
        
        health -= amount;


        if (health <= 0)
        {
            health = 0;
            Invoke(nameof(LoadGameOver), 2f);

        }
        // This Updates the health text on screen to show how much health is left after a collision
        healthText.text = "HEALTH: " + health;

        // Every damage taken the car change color to red.
        colorChanger.color = Color.red;

        // Waits 0.3 seconds, then calls SetColorBack to return the car to its normal color (White)
        Invoke(nameof(SetColorBack), 0.3f);
    }

    void LoadGameOver()
    {
        SceneManager.LoadScene("GameOver");
    }

    // This set to the orginal color.
    void SetColorBack()
    {
        colorChanger.color = Color.white;
    }

    IEnumerator BoostTimer()
    {
        moveSpeed = boostSpeed;
        boostText.gameObject.SetActive(true);
        yield return new WaitForSeconds(boosDuration);
        moveSpeed = regularSpeed;
        boostText.gameObject.SetActive(false);

    }

    IEnumerator DamageColdown()
    {
        isVunerbale = false;
        yield return new WaitForSeconds(1f);
        isVunerbale = true;
    }


    

    

    // Public method called from Collision.cs to increase points each time the driver delivers a package to a customer
    public void AddScores(int points)
    {
        score += points;
        // Updates the UI text on screen to show the player's current score
        scoreText.text = "SCORE: " + score;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        moveSpeed = regularSpeed;
        boostText.gameObject.SetActive(false);
        // Deducts 1 health point when the car collides with an obstacle
        TakeDamage(1);

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        boostText.gameObject.SetActive(false);
        
        // Sets Health and Score UI text to active so they appear on screen when the game starts
        healthText.gameObject.SetActive(true);
        healthText.text = "HEALTH: " + health;
        scoreText.gameObject.SetActive(true);
        scoreText.text = "SCORE: " + score;

        // Connects colorChanger to the car's SpriteRenderer component when the game starts
        colorChanger = GetComponentInChildren<SpriteRenderer>();

    }

    // Update is called once per frame
    void Update()
    {
        float move = 0f;
        float steer = 0f;
        

        if (Keyboard.current.wKey.isPressed)
        {
            move = 1f;
        }

        if (Keyboard.current.sKey.isPressed)
        {
            move = -1f;
        }

        if (Keyboard.current.aKey.isPressed)
        {
            steer = 1f;
        }

        if (Keyboard.current.dKey.isPressed)
        {
            steer = -1f;
        }

        float moveAmount = move * moveSpeed * Time.deltaTime;
        float steerAmount = steer * steerSpeed* Time.deltaTime;

        transform.Rotate(0, 0, steerAmount);
        transform.Translate(0, moveAmount, 0);
    }


}
