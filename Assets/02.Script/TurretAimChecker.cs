using UnityEngine;

public class TurretAimChecker : MonoBehaviour
{
    [Header("타켓")]
    [SerializeField] private Transform target;

    [Header("조준 허용 각도")]
    [SerializeField] private float fireAngleThreshold = 5f;

    private bool isAimed = false;

    private void Update()
    {
        if(target == null)
        {
            return;
        }

        Vector3 targetDirection = target.position - transform.position;

        targetDirection.Normalize();

        Vector3 muzzleDirection = transform.forward;

        float angle = Vector3.Angle(muzzleDirection, targetDirection);

        if (angle < fireAngleThreshold)
        {
            isAimed = true;
            Debug.Log("조준 완료!!");
        }
        else
        {
            isAimed = false;
        }
    }
}
