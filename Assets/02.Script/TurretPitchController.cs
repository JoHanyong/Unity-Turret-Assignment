using UnityEngine;

public class TurretPitchController : MonoBehaviour
{
    [Header("타겟")]
    [SerializeField] private Transform target;

    [Header("Pitch 속도")]
    [SerializeField] private float pitchSpeed = 5f;

    [Header("Pitch 각도 제한")]
    [SerializeField] private float minPitch = -45f;
    [SerializeField] private float maxPitch = 20f;

    private void Update()
    {
        if (target == null)
        {
            return;
        }

        // 타겟 방향 구하기
        Vector3 direction = target.position - transform.position;

        // 수평 거리 구하기
        float horizontalDistance = new Vector2(direction.x, direction.z).magnitude;

        // 위아래 각도 구하기
        float targetPitch = -Mathf.Atan2(direction.y, horizontalDistance) * Mathf.Rad2Deg;

        // 각도 제한
        targetPitch = Mathf.Clamp(targetPitch, minPitch, maxPitch);

        // 부드럽게 회전
        Quaternion targetRotation = Quaternion.Euler(targetPitch, 0f, 0f);

        transform.localRotation = Quaternion.Slerp(
            transform.localRotation,
            targetRotation,
            pitchSpeed * Time.deltaTime
        );
    }
}
