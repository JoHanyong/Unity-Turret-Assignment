using UnityEngine;

public class ProjectileMover : MonoBehaviour
{
    [Header("발사체 속도")]
    [SerializeField] private float speed = 24f;

    [Header("발사체 생존시간")]
    [SerializeField] private float lifeTime = 3f;

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        transform.position += transform.forward * speed * Time.deltaTime;
    }
}
