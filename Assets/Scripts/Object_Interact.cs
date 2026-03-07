using UnityEngine;

public class Object_Interact : MonoBehaviour
{
    public static Object_Interact instance;

    [Header("Settings")]
    public Transform inspectPoint;      // Điểm trống trước Camera
    public float rotationSpeed = 500f;
    public float moveSpeed = 10f;       // Tốc độ bay của vật phẩm tới mắt

    private Transform currentObject;
    private Vector3 originalPosition;
    private Quaternion originalRotation;
    private bool isInspecting = false;

    void Awake() => instance = this;

    void Update()
    {
        if (!isInspecting || currentObject == null) return;

        // 1. Luôn giữ vật phẩm ở vị trí InspectPoint (mượt mà)
        currentObject.position = Vector3.Lerp(currentObject.position, inspectPoint.position, Time.deltaTime * moveSpeed);

        // 2. Thoát khi nhấn ESC hoặc Q
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Q))
        {
            StopInspect();
        }

        // 3. Xoay vật phẩm bằng chuột trái
        if (Input.GetMouseButton(0))
        {
            float rotX = Input.GetAxis("Mouse Y") * rotationSpeed * Time.deltaTime;
            float rotY = -Input.GetAxis("Mouse X") * rotationSpeed * Time.deltaTime;

            currentObject.Rotate(Camera.main.transform.up, rotY, Space.World);
            currentObject.Rotate(Camera.main.transform.right, rotX, Space.World);
        }
    }

    public void StartInspect(Transform obj)
    {
        if (isInspecting) return;

        isInspecting = true;
        currentObject = obj;

        // Lưu thông tin cũ
        originalPosition = obj.position;
        originalRotation = obj.rotation;

        // Tạm thời tắt Collider để không vướng Raycast khi đang xem
        if (currentObject.GetComponent<Collider>())
            currentObject.GetComponent<Collider>().enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void StopInspect()
    {
        isInspecting = false;

        // Trả về vị trí cũ
        currentObject.position = originalPosition;
        currentObject.rotation = originalRotation;

        // Bật lại Collider
        if (currentObject.GetComponent<Collider>())
            currentObject.GetComponent<Collider>().enabled = true;

        currentObject = null;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}