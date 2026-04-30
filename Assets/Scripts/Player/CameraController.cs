using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform player; // player mà camera follow
    public float cameraHeight = 1f; // độ cao camera so vs player
    public float smoothSpeed = 10f; // độ mượt lerp quay hay ngẩng
    public LayerMask collisionMask; // layer check va chạm tg
    private RaycastHit hit; // thông tin va chạm 
    public float cameraRadius = 0f; // bán kính của SphereCast cũng là kc vs player
    private Vector3 desiredPosition; // vị trí sau khi check va chạm
    private Vector3 targetPosition; // vị trí mục tiêu - lý tưởng

    private void LateUpdate()
    {
        // vị trí lý tưởng = vị trí ban đầu của player + hg forward để đẩy ra phía trc
        // + vs độ cao để nâng lên
        targetPosition = player.position + player.forward * cameraRadius 
            + Vector3.up * cameraHeight;
        // đặt = vị trí lý tg
        desiredPosition = targetPosition;
        // kiểm tra va chạm
        // điểm bắt đầu độ cao camera
        // ở đây cameraRadius là  0 =>  bằng vs tia raycast
        if(Physics.SphereCast(player.position + Vector3.up * cameraHeight,
            cameraRadius, (desiredPosition - (player.position + Vector3.up * cameraHeight
            )).normalized, out hit, cameraRadius, collisionMask))
        {
            desiredPosition = hit.point + hit.normal * cameraRadius;
        }
        transform.position = Vector3.Lerp(transform.position,
            desiredPosition, smoothSpeed * Time.deltaTime);
    }
}
