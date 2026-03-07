using UnityEngine;

public class HammerItem : MonoBehaviour
{
    public void PickUp()
    {
        // 1. Lưu trạng thái và hiện Icon ở góc màn hình
        InventoryManager.instance.GetHammer();

        // 2. Hiện thông báo "Bạn đã có búa" (không có chữ E)
        // Daddy dùng hàm ShowNotification em viết thêm ở dưới nhé
        HUDController.instance.ShowNotification("Bạn đã có búa!");

        // 3. Cho cái búa biến mất
        gameObject.SetActive(false);
    }
}