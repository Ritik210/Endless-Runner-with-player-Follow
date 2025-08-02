using UnityEngine;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f; // Speed at which the player moves forward
    public float laneWidth = 1.5f; // Distance between lanes
    public float jumpForce = 8f; // Force applied when jumping
    private Rigidbody rb;

    private int lane = 0; // 0 = middle, -1 = left, 1 = right
    private bool isGrounded = true;

    private float[] lanePositions = { 0.5f, 2.0f, 3.5f };

    public RemotePlayerController remotePlayer;

    private Vector3 lastSentPosition;
    private float positionThreshold = 0.1f; // Min distance before sending an update

    private Vector2 touchStartPos;
    private bool isTouching = false;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        transform.position = new Vector3(2.0f, transform.position.y, transform.position.z);
        lastSentPosition = transform.position;
    }

    void Update()
    {
        //increase speed over time
        moveSpeed += Time.deltaTime * 0.01f;
        // Move forward continuously
        transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);
        DetectTouchInput();

        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            MoveLane(-1);
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            MoveLane(1);
        }
        else if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            Jump();
        }

        // Send position only if it has changed significantly
        if (Vector3.Distance(transform.position, lastSentPosition) > positionThreshold)
        {
            SendPositionToRemote();
        }
    }

    void DetectTouchInput()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            // Check if touch started on the right half of the screen
            if (touch.phase == TouchPhase.Began && touch.position.x > Screen.width / 2)
            {
                touchStartPos = touch.position;
                isTouching = true;
            }

            if (touch.phase == TouchPhase.Ended && isTouching)
            {
                Vector2 touchEndPos = touch.position;
                float swipeX = touchEndPos.x - touchStartPos.x;
                float swipeY = touchEndPos.y - touchStartPos.y;

                if (Mathf.Abs(swipeX) > Mathf.Abs(swipeY))  // Left-Right Swipe
                {
                    if (swipeX > 0) MoveLane(1);
                    else MoveLane(-1);
                }
                else if (swipeY > 0 && isGrounded)  // Swipe Up = Jump
                {
                    Jump();
                }

                isTouching = false;
            }
        }
    }

    void MoveLane(int direction)
    {
        lane += direction;
        lane = Mathf.Clamp(lane, -1, 1);
        float targetX = lanePositions[lane + 1];
        Vector3 targetPosition = new Vector3(targetX, transform.position.y, transform.position.z);
        transform.position = targetPosition;

        // Send updated position to remote player
        if (remotePlayer != null)
        {
            remotePlayer.UpdateRemotePosition(transform.position);
        }
    }

    void Jump()
    {
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
        isGrounded = false;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    void SendPositionToRemote()
    {
        if (remotePlayer != null)
        {
            Vector3 quantizedPosition = new Vector3(
                Mathf.Round(transform.position.x * 10) / 10,
                Mathf.Round(transform.position.y * 10) / 10,
                Mathf.Round(transform.position.z * 10) / 10
            );

            remotePlayer.UpdateRemotePosition(quantizedPosition);
            lastSentPosition = transform.position;

            RemoteEventManager.Instance.CompareDataSizes(transform.position,quantizedPosition);

            Debug.Log($"[SENT] Position: {transform.position} | Data Size: {sizeof(float) * 3} bytes");
        }
    }
}
