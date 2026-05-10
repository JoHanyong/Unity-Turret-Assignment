using UnityEngine;

public class TurretShooter : MonoBehaviour
{
    [Header("타겟")]
    [SerializeField] private Transform target;

    [Header("발사 위치")]
    [SerializeField] private Transform muzzlePoint;

    [Header("발사 설정")]
    [SerializeField] private float fireAngleThreshold = 5f;
    [SerializeField] private float fireInterval = 0.5f;

    private float fireTimer = 0f;

    private void Update()
    {
        if (target == null || muzzlePoint == null)
        {
            return;
        }

        
        fireTimer += Time.deltaTime;

        bool isAimed = CheckAim();

        if (isAimed && fireTimer >= fireInterval)
        {
            Fire();

           
            fireTimer = 0f;
        }
    }

    private bool CheckAim()
    {
        
        Vector3 targetDirection = target.position - muzzlePoint.position;

        targetDirection.Normalize();

        float angle = Vector3.Angle(muzzlePoint.forward, targetDirection);

        return angle <= fireAngleThreshold;
    }

    private void Fire()
    {
        GameObject projectile = GameObject.CreatePrimitive(PrimitiveType.Sphere);

        projectile.name = "Projectile";

        projectile.transform.position = muzzlePoint.position;
        projectile.transform.rotation = muzzlePoint.rotation;

        projectile.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);

        projectile.AddComponent<ProjectileMover>();

        Debug.Log("발사!");
    }
}
