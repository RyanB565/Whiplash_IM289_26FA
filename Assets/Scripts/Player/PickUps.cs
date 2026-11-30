using Unity.VisualScripting;
using UnityEngine;

public class PickUps : MonoBehaviour
{
    private PlayerController playerController;
    private PlayerHealth playerHealth;
    private UIGameManager uiGameManager;
    [SerializeField] private AudioSource pickUpsSound;
    [SerializeField] private GameObject HealthUpText;
    [SerializeField] private GameObject HeartUpText;
    [SerializeField] private GameObject SpeedUpText;
    [SerializeField] private GameObject DamageUpText;
    

    void Start()
    {
        playerController = FindFirstObjectByType<PlayerController>();
        playerHealth = FindFirstObjectByType<PlayerHealth>();
        uiGameManager = FindFirstObjectByType<UIGameManager>();
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("HealthPickUp"))
        {
            Instantiate(HealthUpText, gameObject.transform);
            playerHealth.Refill();
            PickUpsSfx();
            Destroy(collision.gameObject);
        }

        if (collision.CompareTag("MaxHealthBoost"))
        {
            Instantiate(HeartUpText, gameObject.transform);
            playerHealth.ExtraHearts();
            PickUpsSfx();
            Destroy(collision.gameObject);
        }

        if (collision.CompareTag("DamageBoost"))
        {
            Instantiate(DamageUpText, gameObject.transform);
            playerController.DamageBoost();
            PickUpsSfx();
            Destroy(collision.gameObject);
        }

        if (collision.CompareTag("SpeedBoost"))
        {
            Instantiate(SpeedUpText, gameObject.transform);
            playerController.moveSpeed += 1f;
            PickUpsSfx();
            Destroy(collision.gameObject);
        }
    }

    private void PickUpsSfx()
    {
        pickUpsSound.Play();
    }

    
}
