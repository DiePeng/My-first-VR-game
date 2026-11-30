using UnityEngine;
using Unity.XR.CoreUtils;

[DefaultExecutionOrder(10000)]
[RequireComponent(typeof(XROrigin), typeof(CharacterController))]
public class PlayerWallCollision : MonoBehaviour
{
    private XROrigin origin;
    private CharacterController body;
    private Vector3 previousHead;

    private void OnEnable()
    {
        origin = GetComponent<XROrigin>();
        body = GetComponent<CharacterController>();
        previousHead = origin.Camera.transform.position;
    }

    private void LateUpdate()
    {
        var head = origin.Camera.transform.position;
        var remaining = Vector3.ProjectOnPlane(head - previousHead, Vector3.up);
        var allowed = Vector3.zero;
        var height = Mathf.Max(body.radius * 2, head.y - transform.position.y);
        var bottom = new Vector3(previousHead.x, transform.position.y + body.radius + .04f, previousHead.z);
        var top = bottom + Vector3.up * Mathf.Max(0, height - body.radius * 2 - .04f);
        for (var slide = 0; slide < 3 && remaining.sqrMagnitude > .000001f; slide++)
        {
            var distance = remaining.magnitude;
            var direction = remaining / distance;
            var hits = Physics.CapsuleCastAll(bottom + allowed, top + allowed, body.radius,
                direction, distance + .015f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            var nearest = distance + .015f;
            var normal = Vector3.zero;
            foreach (var hit in hits)
            {
                if (hit.collider.transform.IsChildOf(transform) || hit.distance >= nearest)
                    continue;
                nearest = hit.distance;
                normal = hit.normal;
            }
            var travel = Mathf.Min(distance, Mathf.Max(0, nearest - .015f));
            allowed += direction * travel;
            remaining -= direction * travel;
            if (normal == Vector3.zero)
                break;
            remaining = Vector3.ProjectOnPlane(remaining, normal);
            remaining.y = 0;
        }
        var requested = Vector3.ProjectOnPlane(head - previousHead, Vector3.up);
        transform.position += allowed - requested;
        var localHead = transform.InverseTransformPoint(origin.Camera.transform.position);
        body.height = Mathf.Max(body.radius * 2, localHead.y);
        body.center = new Vector3(localHead.x, body.height * .5f + body.skinWidth, localHead.z);
        previousHead = origin.Camera.transform.position;
    }
}
