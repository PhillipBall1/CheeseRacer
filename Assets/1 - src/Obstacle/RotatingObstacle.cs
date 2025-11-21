using UnityEngine;

public class RotatingObstacle : MonoBehaviour
{
    public float rotationSpeed = 45f;
    public float rotateAxis = -1f;

    void Update()
    {
        transform.Rotate(new Vector3(0, 0, rotateAxis) * rotationSpeed * Time.deltaTime);
    }
}
