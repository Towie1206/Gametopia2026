using UnityEngine;

public class DoorTrigger : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private string npcTag = "NPC"; // Thêm tag cho NPC

    [Header("Door Object")]
    [SerializeField] private DoorControler door;

    private void OnTriggerEnter(Collider other)
    {
        // Kiểm tra xem là người chơi HOẶC NPC đi qua
        if (other.CompareTag(playerTag) || other.CompareTag(npcTag))
        {
            door.ToggleDoor();
        }
    }
}