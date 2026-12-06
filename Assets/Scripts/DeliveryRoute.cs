using System.Collections.Generic;
using UnityEngine;

public class DeliveryRoute : MonoBehaviour
{
    [SerializeField] GameObject package;
    [SerializeField] Transform customer;
    [SerializeField] Transform player;
    [SerializeField] Transform[] roadPoints;
    [SerializeField, Min(0)] float minimumPairDistance = 8f;
    [SerializeField, Min(0)] float minimumPlayerDistance = 3f;

    int previousPackagePoint = -1;
    int previousCustomerPoint = -1;

    public void CollectPackage()
    {
        // Keep the object so the next delivery can reuse it.
        package.SetActive(false);
    }

    public bool MoveToNextDelivery()
    {
        if (package == null || customer == null || player == null ||
            roadPoints == null || roadPoints.Length < 2)
        {
            Debug.LogWarning("Delivery route is missing its required references.", this);
            return false;
        }

        List<Vector2Int> validPairs = new List<Vector2Int>();

        for (int packageIndex = 0; packageIndex < roadPoints.Length; packageIndex++)
        {
            Transform packagePoint = roadPoints[packageIndex];

            if (!IsAvailablePoint(packagePoint, packageIndex))
            {
                continue;
            }

            for (int customerIndex = 0; customerIndex < roadPoints.Length; customerIndex++)
            {
                Transform customerPoint = roadPoints[customerIndex];

                if (customerIndex == packageIndex ||
                    !IsAvailablePoint(customerPoint, customerIndex) ||
                    Vector3.Distance(packagePoint.position, customerPoint.position) < minimumPairDistance)
                {
                    continue;
                }

                validPairs.Add(new Vector2Int(packageIndex, customerIndex));
            }
        }

        if (validPairs.Count == 0)
        {
            Debug.LogWarning("No valid package/customer pair was found. Check the road points and distance settings.", this);
            return false;
        }

        Vector2Int selectedPair = validPairs[Random.Range(0, validPairs.Count)];
        previousPackagePoint = selectedPair.x;
        previousCustomerPoint = selectedPair.y;

        package.transform.position = roadPoints[selectedPair.x].position;
        customer.position = roadPoints[selectedPair.y].position;
        package.SetActive(true);
        customer.gameObject.SetActive(true);

        return true;
    }

    bool IsAvailablePoint(Transform point, int pointIndex)
    {
        if (point == null ||
            pointIndex == previousPackagePoint ||
            pointIndex == previousCustomerPoint)
        {
            return false;
        }

        return Vector3.Distance(point.position, player.position) >= minimumPlayerDistance;
    }

    public void CompleteRoute()
    {
        package.SetActive(false);
        customer.gameObject.SetActive(false);
    }

    void OnDrawGizmosSelected()
    {
        if (roadPoints == null)
        {
            return;
        }

        Gizmos.color = Color.cyan;

        foreach (Transform roadPoint in roadPoints)
        {
            if (roadPoint != null)
            {
                Gizmos.DrawWireSphere(roadPoint.position, 0.3f);
            }
        }
    }
}
