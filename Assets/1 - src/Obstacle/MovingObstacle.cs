using UnityEngine;

public class MovingObstacle : MonoBehaviour
{
    public float speed = 3f; 
    public float movementRange = 5f; 
    public Vector3 movementAxis = Vector3.right;

    private Vector3 initialLocalPosition;

    void Start()
    {
        initialLocalPosition = transform.localPosition;
    }

    void Update()
    {
        float offset = Mathf.Sin(Time.time * speed) * movementRange;
        Vector3 relativeMovement = movementAxis.normalized * offset;

        transform.localPosition = initialLocalPosition + relativeMovement;
    }
}
