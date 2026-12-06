using TMPro;
using UnityEngine;

public class DeliveryUI : MonoBehaviour
{
    [SerializeField] TMP_Text deliveryText;
    [SerializeField] TMP_Text statusText;

    public void UpdateDisplay(int deliveriesCompleted, int deliveryGoal, bool hasPackage)
    {
        deliveryText.text = $"Deliveries: {deliveriesCompleted} / {deliveryGoal}";

        // Completion takes priority over the pickup and delivery instructions.
        if (deliveriesCompleted >= deliveryGoal)
        {
            statusText.text = "All deliveries complete!";
        }
        else if (hasPackage)
        {
            statusText.text = "Deliver to a customer!";
        }
        else
        {
            statusText.text = "Find a package!";
        }
    }
}
