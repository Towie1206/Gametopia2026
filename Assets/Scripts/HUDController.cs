using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class HUDController : MonoBehaviour
{
    public static HUDController instance;

    [SerializeField] TMP_Text interactionText;

    private void Awake()
    {
        // 1. Tối ưu Singleton để tránh lỗi nhiều instance
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // Đảm bảo lúc đầu game text này ẩn đi
        DisableInteractionText();
    }

    // Dùng cho việc hiện gợi ý tương tác (Nhấn E để...)
    public void EnableInteractionText(string text)
    {
        if (interactionText == null) return; // Check lỗi Null

        interactionText.text = text + " (E)";
        interactionText.gameObject.SetActive(true);
    }

    public void DisableInteractionText()
    {
        if (interactionText == null) return;
        interactionText.gameObject.SetActive(false);
    }

    // --- TÍNH NĂNG MỚI: Hiện thông báo nhặt đồ rồi tự ẩn ---
    // Thêm vào trong class HUDController
    public void ShowNotification(string message)
    {
        StopAllCoroutines();
        StartCoroutine(NotificationRoutine(message));
    }

    private System.Collections.IEnumerator NotificationRoutine(string message)
    {
        interactionText.text = message; // Hiện text thuần, không cộng thêm (E)
        interactionText.gameObject.SetActive(true);

        yield return new WaitForSeconds(2f); // Hiện trong 2 giây

        interactionText.gameObject.SetActive(false);
    }   
}
