using Unity.Collections;
using UnityEngine;

public class TargetRailMover : MonoBehaviour
{
    [Header("회전속도")]
    [SerializeField] private float rotateSpeed = 30f;

    private void Update()
    {
        transform.Rotate(0f, rotateSpeed * Time.deltaTime, 0f);
    }
}
