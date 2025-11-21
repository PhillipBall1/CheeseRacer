using UnityEngine;

public class PulsingObstacle : MonoBehaviour
{
    public float scaleSpeed = 2f;
    public float minScale = 0.5f; 
    public float maxScale = 1.5f; 

    private Vector3 initialScale;

    void Start()
    {
        initialScale = transform.localScale;
    }

    void Update()
    {
        float scaleFactor = Mathf.Lerp(minScale, maxScale, (Mathf.Sin(Time.time * scaleSpeed) + 1f) / 2f);
        transform.localScale = initialScale * scaleFactor;
    }
}
