using UnityEngine;
using TMPro;

public class NPCController : MonoBehaviour
{
    [Header("Waypoints")]
    [SerializeField] private Transform startPoint;
    [SerializeField] private Transform endPoint;

    [Header("UI & Door")]
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private DoorControler doorToOpen;

    private float travelDuration;
    private float elapsedTime = 0f;
    private bool isMoving = false;

    private void Start()
    {
        if (dialogueText != null) dialogueText.gameObject.SetActive(false);
        // Đưa NPC về điểm bắt đầu và ẩn đi lúc đầu game
        if (startPoint != null) transform.position = startPoint.position;
        gameObject.SetActive(false);
    }

    public void StartChasing(float duration)
    {
        gameObject.SetActive(true);
        transform.position = startPoint.position;
        transform.rotation = startPoint.rotation;

        travelDuration = duration;
        elapsedTime = 0f;
        isMoving = true;
    }

    private void Update()
    {
        if (!isMoving) return;

        if (elapsedTime < travelDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / travelDuration;

            // Di chuyển và xoay NPC từ Start đến End
            transform.position = Vector3.Lerp(startPoint.position, endPoint.position, t);
            transform.rotation = Quaternion.Lerp(startPoint.rotation, endPoint.rotation, t);
        }
        else
        {
            ReachDestination();
        }
    }

    private void ReachDestination()
    {
        isMoving = false;
        transform.position = endPoint.position; // Khớp vị trí cuối cùng

        // Hiện chữ
        if (dialogueText != null)
        {
            dialogueText.gameObject.SetActive(true);
            dialogueText.text = "BIẾN ĐI!!!";
        }

        // Mở cửa ngay khi đến nơi
        if (doorToOpen != null)
        {
            doorToOpen.ToggleDoor();
        }
    }
}   