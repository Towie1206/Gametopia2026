using UnityEngine;
using UnityEngine.UI; // Nếu dùng Image

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager instance;
    public bool hasHammer = false;

    [Header("UI Settings")]
    public GameObject hammerIconUI; // Kéo cái Icon búa ở góc màn hình vào đây

    private void Awake()
    {
        instance = this;
        if (hammerIconUI != null) hammerIconUI.SetActive(false); // Lúc đầu ẩn đi
    }

    public void GetHammer()
    {
        hasHammer = true;
        if (hammerIconUI != null) hammerIconUI.SetActive(true); // Hiện icon minh chứng đang có búa
    }
}