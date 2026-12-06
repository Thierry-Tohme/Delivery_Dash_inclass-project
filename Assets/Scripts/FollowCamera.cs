using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    public Transform target;
    public float smoothness = 5f;
    public Vector2 offset;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (target == null) return;
        float x = target.position.x + offset.x;
        float y = target.position.y + offset.y;

        Vector3 wantedPosition = new Vector3 (x, y, transform.position.z);
        transform.position = Vector3.Lerp(transform.position, wantedPosition, smoothness * Time.deltaTime);
    }
}
