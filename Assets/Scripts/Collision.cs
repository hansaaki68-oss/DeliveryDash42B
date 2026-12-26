using UnityEngine;

public class Collision : MonoBehaviour
{
    // Driver driver, connects to the Driver script so we can update the score when a package is delivered
    Driver driver;


    [SerializeField] AudioClip pickupSFX;
    [SerializeField] [Range(0,1)] float pickupVolume = 0.5f;
    [SerializeField] AudioClip deliverySFX;
    [SerializeField] [Range(0,1)] float deliveryVolume = 0.5f;



    bool hasPackage = false;

    [SerializeField] float destroyDelay = 0.5f;


    void Start()
    {
        // this links the driver variable to the Driver script attached to this car
        driver = GetComponent<Driver>();
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Pickup") && hasPackage == false)
        {
            Debug.Log("Package Collected");
            AudioSource.PlayClipAtPoint(pickupSFX, Camera.main.transform.position, pickupVolume);
            hasPackage = true;  
            GetComponent<ParticleSystem>().Play();
            Destroy(collision.gameObject, destroyDelay);            
        }

        if (collision.CompareTag("Customer") && hasPackage)
        {
            Debug.Log("Package Delivered");
            AudioSource.PlayClipAtPoint(deliverySFX, Camera.main.transform.position, deliveryVolume);
            hasPackage = false;
            GetComponent<ParticleSystem>().Stop();
            // This adds 1 point to the score and updates the score text each time a package is delivered to a customer
            driver.AddScores(1);
        }
        
    }
}
