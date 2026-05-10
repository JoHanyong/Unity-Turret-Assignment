using UnityEngine;

public class TurretYawController : MonoBehaviour
{
    [Header("타겟")] 
    [SerializeField] private Transform target;

    [Header("회전속도")]
    [SerializeField] private float rotationSpeed = 5f;

    private void Update()
    {
        if(target == null)
        {
            return; 
        }

        Vector3 direction = target.position - transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
        {
            return;
        }

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime);
    }
}
