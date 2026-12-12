using UnityEngine;

public class ExplorationCamera : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0, 10, 0);
    [SerializeField] private float followSpeed = 10f;

    private void Awake()
    {
        transform.position = target.position + offset;
    }
    private void LateUpdate()
    {
        Vector3 targetPosition = target.position + offset;

        transform.position = Vector3.Lerp(transform.position, targetPosition, followSpeed * Time.deltaTime);
    }
}
