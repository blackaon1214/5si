using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public float mouseSensitivity = 100f;
    public float distance = 5f;
    public float height = 2f;

    private float rotationX = 0f;
    private float rotationY = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void LateUpdate()
    {
        if (player == null) return;

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        rotationY += mouseX;
        rotationX -= mouseY;
        rotationX = Mathf.Clamp(rotationX, -30f, 60f);

        // 카메라 위치 계산
        Quaternion rotation = Quaternion.Euler(rotationX, rotationY, 0);
        Vector3 offset = rotation * new Vector3(0, height, -distance);
        transform.position = player.position + offset;

        // 플레이어 바라보기
        transform.LookAt(player.position + Vector3.up * height);

        // 플레이어 몸체 좌우 회전
        player.rotation = Quaternion.Euler(0, rotationY, 0);
    }
}