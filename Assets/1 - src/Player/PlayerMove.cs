using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerMove : MonoBehaviour
{
	public float moveSpeed = 5f;
	
    public bool canMove;
	private CharacterController controller;
	public bool firstPerson = false;
	
	private Quaternion playerRot = Quaternion.Euler(0, 0, 0);

    private Quaternion rightRot = Quaternion.Euler(0, 0, -1); 
    private Quaternion leftRot = Quaternion.Euler(0, 0, 1);  
    private Quaternion backRot = Quaternion.Euler(1, 0, 0); 
    private Quaternion forRot = Quaternion.Euler(-1, 0, 0);  
    private Vector3 currentMovement = Vector3.zero;

    public float rampSpeed = 40f;
    private float rotationSpeed = 10f;
    private GameObject activeModel;
    private PlayerData pd;

    private void Start()
	{
        pd = GetComponent<PlayerData>();
        controller = GetComponent<CharacterController>();
		canMove = false;
        activeModel = transform.Find("Model").gameObject;
        SetFirstPerson(false);
    }

    void Update()
    {
        float targetMoveX = 0f;
        float targetMoveZ = 0f;

        if (Input.GetKey(pd.GetForwardKey())) targetMoveZ = 1f;

        if (Input.GetKey(pd.GetBackwardKey())) targetMoveZ = -1f;

        if (Input.GetKey(pd.GetRightKey())) targetMoveX = 1f;

        if (Input.GetKey(pd.GetLeftKey())) targetMoveX = -1f;

        float moveX = Mathf.Lerp(currentMovement.x, -targetMoveX, Time.deltaTime * rampSpeed);
        float moveZ = Mathf.Lerp(currentMovement.z, -targetMoveZ, Time.deltaTime * rampSpeed);

        if (Mathf.Abs(moveX) < 0.01f) moveX = 0f;
        if (Mathf.Abs(moveZ) < 0.01f) moveZ = 0f;

        currentMovement = new Vector3(moveX, 0f, moveZ);

        Quaternion currentRot = activeModel.transform.rotation;
        if (moveX > 0)
            activeModel.transform.rotation = Quaternion.Lerp(activeModel.transform.rotation, rightRot, Time.deltaTime * rotationSpeed);
        else if (moveX < 0)
            activeModel.transform.rotation = Quaternion.Lerp(activeModel.transform.rotation, leftRot, Time.deltaTime * rotationSpeed);
        else if (moveZ > 0)
            activeModel.transform.rotation = Quaternion.Lerp(activeModel.transform.rotation, forRot, Time.deltaTime * rotationSpeed);
        else if (moveZ < 0)
            activeModel.transform.rotation = Quaternion.Lerp(activeModel.transform.rotation, backRot, Time.deltaTime * rotationSpeed);
        else
            activeModel.transform.rotation = Quaternion.Lerp(activeModel.transform.rotation, playerRot, Time.deltaTime * rotationSpeed);

        if (moveX != 0)
        {
            float leanAngle = moveX * rotationSpeed;
            Quaternion targetLeanRotation = Quaternion.Euler(0f, -leanAngle, 0f);
            activeModel.transform.rotation = Quaternion.Lerp(currentRot, targetLeanRotation, Time.deltaTime * rotationSpeed);
        }

        if (moveX == 0 && moveZ == 0)
        {
            activeModel.transform.rotation = Quaternion.Lerp(currentRot, playerRot, Time.deltaTime * rotationSpeed);
        }

        Vector3 movement = currentMovement * moveSpeed * Time.deltaTime;
        if (canMove) controller.Move(movement);
    }

    public void SetSpeed(float speed)
    {
        moveSpeed = speed;
    }

    public void SetFirstPerson(bool fp)
    {
        if(fp)
        {
            rightRot = Quaternion.Euler(0, 13, 0);
            leftRot = Quaternion.Euler(0, -13, 0);
            backRot = Quaternion.Euler(0, 0, 0);
            forRot = Quaternion.Euler(0, 0, 0);
            rotationSpeed = 7f;
        }
        else
        {
            rightRot = Quaternion.Euler(0, 0, -30);
            leftRot = Quaternion.Euler(0, 0, 30);
            backRot = Quaternion.Euler(10, 0, 0);
            forRot = Quaternion.Euler(-10, 0, 0);
            rotationSpeed = 15f;
        }
    }
}
