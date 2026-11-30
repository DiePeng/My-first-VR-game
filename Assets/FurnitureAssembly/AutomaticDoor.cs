using UnityEngine;

public class AutomaticDoor : MonoBehaviour
{
    public Transform playerHead;
    public float openDistance = 1.6f;
    public float closeDistance = 2f;
    public float openingAngle = 100f;
    public float angularSpeed = 140f;
    public float closeDelay = 1.5f;

    private Quaternion closedRotation;
    private Vector3 doorwayCenter;
    private Vector3 doorwayNormal;
    private float currentAngle;
    private float targetAngle;
    private float lastNearbyTime;

    private void Awake()
    {
        closedRotation = transform.localRotation;
        doorwayCenter = GetComponent<Renderer>().bounds.center;
        doorwayNormal = transform.forward;
    }

    private void Start()
    {
        if (playerHead == null && Camera.main != null)
            playerHead = Camera.main.transform;
    }

    private void Update()
    {
        if (playerHead == null)
            return;
        var offset = playerHead.position - doorwayCenter;
        var distance = Vector3.ProjectOnPlane(offset, Vector3.up).magnitude;
        var nearby = Mathf.Abs(offset.y) < 1.5f && distance < closeDistance;
        if (nearby)
            lastNearbyTime = Time.time;
        if (nearby && distance < openDistance && Mathf.Abs(targetAngle) < .1f)
            targetAngle = Vector3.Dot(offset, doorwayNormal) >= 0 ? openingAngle : -openingAngle;
        if (!nearby && Time.time - lastNearbyTime > closeDelay)
            targetAngle = 0;
        currentAngle = Mathf.MoveTowards(currentAngle, targetAngle, angularSpeed * Time.deltaTime);
        transform.localRotation = closedRotation * Quaternion.Euler(0, currentAngle, 0);
    }
}

