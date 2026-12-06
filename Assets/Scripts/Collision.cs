using UnityEngine;

public class Collision : MonoBehaviour
{
    bool hasPackage;
    [SerializeField] Driver player;
    [SerializeField] DeliveryRoute deliveryRoute;
    // UI
    [SerializeField] DeliveryUI deliveryUI;
    [SerializeField, Min(1)] int deliveryGoal = 3;
    int deliveriesCompleted = 0;
    
    ParticleSystem packageParticles;

    void Start()
    {
        packageParticles = GetComponent<ParticleSystem>();
        packageParticles.Stop();
        deliveryRoute.MoveToNextDelivery();
        // UI
        deliveryUI.UpdateDisplay(deliveriesCompleted, deliveryGoal, hasPackage);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Package") && !hasPackage && deliveriesCompleted < deliveryGoal)
        {
            Debug.Log("Has package");
            hasPackage = true;
            packageParticles.Play();
            deliveryRoute.CollectPackage();
            // UI
            deliveryUI.UpdateDisplay(deliveriesCompleted, deliveryGoal, hasPackage);
        }

        if (collision.CompareTag("Customer") && hasPackage)
        {
            Debug.Log("Delivered package");
            hasPackage = false;
            // Count only a successful delivery, never an empty-handed visit.
            deliveriesCompleted++;
            packageParticles.Stop();
            player.SetSpeed(10);
            if (deliveriesCompleted < deliveryGoal)
            {
                deliveryRoute.MoveToNextDelivery();
            }
            else
            {
                deliveryRoute.CompleteRoute();
            }
            // UI
            deliveryUI.UpdateDisplay(deliveriesCompleted, deliveryGoal, hasPackage);
        }

        if (collision.CompareTag("Boost"))
        {
            player.SetSpeed(20);
            Destroy(collision.gameObject, 0.5f);
        }
    }

}
