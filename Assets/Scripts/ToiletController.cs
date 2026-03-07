using UnityEngine;

public class ToiletController : MonoBehaviour
{
    public Camera mainCamera;
    public Camera puzzleCamera;
    public GameObject puzzleUI;

    public bool isCompleted = false; // Đánh dấu đã xong task

    void Update()
    {
        // 1. Logic nhấn ESC để thoát Puzzle
        if (puzzleUI.activeSelf && Input.GetKeyDown(KeyCode.Escape))
        {
            ClosePuzzle();
        }
    }

    public void OpenPuzzle()
    {
        // 2. Nếu đã sửa xong rồi thì "cấm cửa" không cho vào nữa
        if (isCompleted)
        {
            HUDController.instance.ShowNotification("Bồn cầu này sửa xong rồi mà!");
            return;
        }

        if (InventoryManager.instance.hasHammer)
        {
            mainCamera.enabled = false;
            puzzleCamera.enabled = true;
            puzzleUI.SetActive(true);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            HUDController.instance.ShowNotification("Cần cái búa để mở nắp!");
        }
    }

    public void ClosePuzzle()
    {
        mainCamera.enabled = true;
        puzzleCamera.enabled = false;
        puzzleUI.SetActive(false);

        // Thay FindObjectOfType bằng FindFirstObjectByType
        GameManager gm = Object.FindFirstObjectByType<GameManager>();
        if (gm != null && gm.WinText != null)
        {
            gm.WinText.SetActive(false);
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void FinishTask()
    {
        isCompleted = true; // Lưu trạng thái hoàn thành
        HUDController.instance.ShowNotification("Task hoàn thành: Sửa bồn cầu!");

        // Đợi 2 giây cho daddy kịp nhìn chữ Win rồi mới tự thoát
        Invoke("ClosePuzzle", 2f);
    }
}