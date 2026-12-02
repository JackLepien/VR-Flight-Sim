using UnityEngine;

/// <summary>
/// Keeps the bat (and the rider on it) from passing through the environment.
///
/// The capsule on this GameObject defines the bat's collision volume. Flight movement from the
/// <see cref="TiltController"/> is swept through <see cref="ResolveMove"/>, which stops at
/// obstacles and slides along them. Each frame, after the mount has followed the headset, any
/// remaining overlap from turning, tilting or the rider leaning is pushed back out.
///
/// Wings are not part of the volume, so wingtips can still pass through narrow gaps.
/// </summary>
[DisallowMultipleComponent, RequireComponent(typeof(CapsuleCollider))]
[DefaultExecutionOrder(100)] // After BatRiderMount moves the mount to the rider's head.
public sealed class BatCollision : MonoBehaviour
{
    const int MaxSlideSteps = 3;
    const int MaxDepenetrationSteps = 3;

    [Tooltip("Layers the bat collides with.")]
    [SerializeField] LayerMask m_CollisionLayers = ~0;

    [Tooltip("Gap kept between the bat and surfaces so it doesn't stick to them.")]
    [SerializeField, Min(0.001f)] float m_SkinWidth = 0.05f;

    /// <summary>True while the bat is touching or was pushed out of the environment this frame.</summary>
    public bool IsColliding { get; private set; }

    CapsuleCollider m_Capsule;
    Transform m_Rig;
    readonly RaycastHit[] m_Hits = new RaycastHit[32];
    readonly Collider[] m_Overlaps = new Collider[32];

    void Awake()
    {
        m_Capsule = GetComponent<CapsuleCollider>();
        // Only used as a shape for queries; triggers don't get pushed around by physics.
        m_Capsule.isTrigger = true;

        var controller = GetComponentInParent<TiltController>();
        m_Rig = controller != null ? controller.transform : transform.parent;
    }

    /// <summary>
    /// Returns how far the rig can actually move toward <paramref name="delta"/>, sliding along
    /// anything in the way.
    /// </summary>
    public Vector3 ResolveMove(Vector3 delta)
    {
        if (!isActiveAndEnabled)
            return delta;

        GetWorldCapsule(out var p0, out var p1, out var radius);
        var moved = Vector3.zero;
        bool hitAnything = false;

        for (int i = 0; i < MaxSlideSteps; i++)
        {
            float distance = delta.magnitude;
            if (distance < 1e-5f)
                break;

            var direction = delta / distance;
            if (!Cast(p0 + moved, p1 + moved, radius, direction, distance + m_SkinWidth, out var hit))
            {
                moved += delta;
                break;
            }

            hitAnything = true;
            var step = direction * Mathf.Max(0f, hit.distance - m_SkinWidth);
            moved += step;
            delta = Vector3.ProjectOnPlane(delta - step, hit.normal);
        }

        IsColliding = hitAnything;
        return moved;
    }

    void LateUpdate()
    {
        if (m_Rig == null)
            return;

        var position = transform.position;
        var rotation = transform.rotation;
        var push = Vector3.zero;

        for (int i = 0; i < MaxDepenetrationSteps; i++)
        {
            GetWorldCapsule(out var p0, out var p1, out var radius);
            int count = Physics.OverlapCapsuleNonAlloc(p0 + push, p1 + push, radius, m_Overlaps,
                m_CollisionLayers, QueryTriggerInteraction.Ignore);

            var stepPush = Vector3.zero;
            for (int c = 0; c < count; c++)
            {
                var other = m_Overlaps[c];
                if (IsSelf(other))
                    continue;

                if (Physics.ComputePenetration(m_Capsule, position + push + stepPush, rotation,
                        other, other.transform.position, other.transform.rotation,
                        out var direction, out var depth))
                {
                    stepPush += direction * (depth + 0.001f);
                }
            }

            if (stepPush == Vector3.zero)
                break;
            push += stepPush;
        }

        if (push != Vector3.zero)
        {
            m_Rig.position += push;
            IsColliding = true;
        }
    }

    bool Cast(Vector3 p0, Vector3 p1, float radius, Vector3 direction, float distance, out RaycastHit closest)
    {
        closest = default;
        int count = Physics.CapsuleCastNonAlloc(p0, p1, radius, direction, m_Hits, distance,
            m_CollisionLayers, QueryTriggerInteraction.Ignore);

        bool found = false;
        for (int i = 0; i < count; i++)
        {
            var hit = m_Hits[i];
            // Zero-distance hits are overlaps at the start of the sweep; LateUpdate resolves those.
            if (hit.distance <= 0f || IsSelf(hit.collider))
                continue;
            if (!found || hit.distance < closest.distance)
            {
                closest = hit;
                found = true;
            }
        }
        return found;
    }

    bool IsSelf(Collider other) => other == m_Capsule || (m_Rig != null && other.transform.IsChildOf(m_Rig));

    void GetWorldCapsule(out Vector3 p0, out Vector3 p1, out float radius)
    {
        var scale = transform.lossyScale;
        scale = new Vector3(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z));

        Vector3 axis;
        float axisScale;
        switch (m_Capsule.direction)
        {
            case 0: axis = transform.right; axisScale = scale.x; radius = m_Capsule.radius * Mathf.Max(scale.y, scale.z); break;
            case 1: axis = transform.up; axisScale = scale.y; radius = m_Capsule.radius * Mathf.Max(scale.x, scale.z); break;
            default: axis = transform.forward; axisScale = scale.z; radius = m_Capsule.radius * Mathf.Max(scale.x, scale.y); break;
        }

        var center = transform.TransformPoint(m_Capsule.center);
        float halfSegment = Mathf.Max(0f, m_Capsule.height * 0.5f * axisScale - radius);
        p0 = center - axis * halfSegment;
        p1 = center + axis * halfSegment;
    }
}
