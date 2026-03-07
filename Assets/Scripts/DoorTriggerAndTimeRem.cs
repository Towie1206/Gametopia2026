using System.Collections; // Cần thêm cái này để dùng Coroutine
using TMPro;
using UnityEngine;

public class DoorTriggerAndTimeRem : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private string npcTag = "NPC";
    [SerializeField] private float countdownTime = 5f; // Thời gian đếm ngược

    [Header("UI Settings")]
    [SerializeField] private TextMeshProUGUI timerText; // Kéo thả Text UI vào đây
    [SerializeField] private string messageBeforeTime = "Thời Gian: ";

    [Header("Door Object")]
    [SerializeField] private DoorControler door; //

    [Header("Camera Lock Settings")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Transform lockTarget;
    [SerializeField] private MonoBehaviour[] scriptsToDisable; // Danh sách các script cần tắt (Movement, MouseLook...)

    [Header("NPC")]
    [SerializeField] private NPCController npcScript;

    private bool hasTriggered = false;

    private void Start()
    {
        if (timerText != null) timerText.gameObject.SetActive(false); // Ẩn chữ đi lúc đầu
    }

    private void OnTriggerEnter(Collider other)
    {
        // 1. Nếu là Player chạm vào: Bắt đầu đếm ngược và gọi NPC
        if (other.CompareTag(playerTag) && !hasTriggered)
        {
            hasTriggered = true;
            if (door != null) door.ToggleDoor();

            // Truyền thời gian đếm ngược vào để NPC tính tốc độ
            if (npcScript != null) npcScript.StartChasing(countdownTime);

            StartCoroutine(CountdownAndLock());
        }

        // 2. THÊM ĐOẠN NÀY: Nếu là NPC chạm vào (khi cửa đang đóng chẳng hạn)
        if (other.CompareTag(npcTag))
        {
            // Nếu cửa đang đóng thì mở ra (hoặc tùy logic Toggle của bạn)
            if (door != null) door.ToggleDoor();
        }
    }

    private IEnumerator CountdownAndLock()
    {
        if (timerText != null) timerText.gameObject.SetActive(true); // Hiện chữ lên

        float currentTime = countdownTime;

        while (currentTime > 0)
        {
            // Cập nhật chữ trên màn hình (định dạng 1 chữ số thập phân)
            if (timerText != null)
                timerText.text = messageBeforeTime + currentTime.ToString("F1") + "s";

            currentTime -= Time.deltaTime;
            yield return null; // Đợi 1 khung hình
        }

        // Khi đếm xong
        if (timerText != null) timerText.text = "Hết giờ!";
        LockCamera();

        // Ẩn chữ sau khi đã khoá cam 2 giây (tùy chọn)
        yield return new WaitForSeconds(2f);
        if (timerText != null) timerText.gameObject.SetActive(false);
    }

    private void LockCamera()
    {
        foreach (var script in scriptsToDisable)
        {
            if (script != null) script.enabled = false;
        }

        if (playerCamera != null && lockTarget != null)
        {
            playerCamera.transform.position = lockTarget.position;
            playerCamera.transform.rotation = lockTarget.rotation;
            playerCamera.transform.SetParent(lockTarget);
        }
    }
}