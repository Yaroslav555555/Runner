using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private CharacterController controller;
    private int speed = 3;
    private int lineToMove = 1;
    private float lineDistance = 3;
    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    private void FixedUpdate()
    {
        controller.Move(Vector3.forward * Time.deltaTime * speed);
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.D))
        {
            if (lineToMove < 2)
            {
                lineToMove++;
            }
        }
        if (Input.GetKeyDown(KeyCode.A))
        {
            if (lineToMove > 0)
            {
                lineToMove--;
            }
        }
        Vector3 targetPosition = transform.position.z * transform.forward + transform.position.y * transform.up;
        if (lineToMove == 0)
        {
            targetPosition += Vector3.left * lineDistance;
        }
        else if (lineToMove == 2)
        {
            targetPosition += Vector3.right * lineDistance;
        }
        transform.position = targetPosition;
    }
}
