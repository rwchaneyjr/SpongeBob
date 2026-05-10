using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 2f;
    public float turnSpeed = 8f;

    [Header("Animation")]
    public Animator animatorK;

    [Header("Dance")]
    public KeyCode danceKey = KeyCode.Space;

    void Start()
    {
        if (animatorK == null)
        {
            animatorK = GetComponent<Animator>();
        }
    }

    void Update()
    {
        float moveX = 0f;
        float moveZ = 0f;

        if (Input.GetKey(KeyCode.W)) moveZ += 1f;
        if (Input.GetKey(KeyCode.S)) moveZ -= 1f;
        if (Input.GetKey(KeyCode.A)) moveX -= 1f;
        if (Input.GetKey(KeyCode.D)) moveX += 1f;

        Vector3 moveDir = new Vector3(moveX, 0f, moveZ).normalized;

        bool isMoving = moveDir.magnitude > 0.01f;
        bool isDancing = Input.GetKey(danceKey);

        // Do not move while dancing
        if (!isDancing && isMoving)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDir);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                turnSpeed * Time.deltaTime
            );

            transform.position += moveDir * moveSpeed * Time.deltaTime;
        }

        if (animatorK != null)
        {
            animatorK.SetBool("Dance", isDancing);
            animatorK.SetBool("Walk", isMoving && !isDancing);
            animatorK.SetBool("Idle", !isMoving && !isDancing);
        }
    }
}