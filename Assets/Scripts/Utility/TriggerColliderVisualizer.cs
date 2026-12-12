
using UnityEngine;

public class TriggerColliderVisualizer : MonoBehaviour
{
    private void OnDrawGizmosSelected()
    {
        Collider[] colliders = GetComponents<Collider>();

        foreach (Collider col in colliders)
        {
            if (col == null || !col.isTrigger)
                continue;

            Gizmos.color = Color.green;

            Matrix4x4 oldMatrix = Gizmos.matrix;
            Gizmos.matrix = col.transform.localToWorldMatrix;

            if (col is BoxCollider box)
            {
                Gizmos.DrawWireCube(box.center, box.size);
            }
            else if (col is SphereCollider sphere)
            {
                Gizmos.DrawWireSphere(sphere.center, sphere.radius);
            }
            else if (col is CapsuleCollider capsule)
            {
                DrawCapsule(capsule);
            }
            else if (col is MeshCollider mesh && mesh.sharedMesh != null)
            {
                Gizmos.DrawWireMesh(mesh.sharedMesh);
            }

            Gizmos.matrix = oldMatrix;
        }
    }

    private void DrawCapsule(CapsuleCollider capsule)
    {
        Vector3 center = capsule.center;
        float radius = capsule.radius;
        float halfSegment = Mathf.Max(0, capsule.height * 0.5f - radius);

        Vector3 axis = capsule.direction switch
        {
            0 => Vector3.right,
            1 => Vector3.up,
            _ => Vector3.forward
        };

        Vector3 offset = axis * halfSegment;

        Gizmos.DrawWireSphere(center + offset, radius);
        Gizmos.DrawWireSphere(center - offset, radius);

        Vector3 side1 = Vector3.Cross(axis, Vector3.up).normalized;
        if (side1.sqrMagnitude < 0.01f)
            side1 = Vector3.Cross(axis, Vector3.right).normalized;

        Vector3 side2 = Vector3.Cross(axis, side1).normalized;

        Gizmos.DrawLine(center + offset + side1 * radius,
                        center - offset + side1 * radius);
        Gizmos.DrawLine(center + offset - side1 * radius,
                        center - offset - side1 * radius);
        Gizmos.DrawLine(center + offset + side2 * radius,
                        center - offset + side2 * radius);
        Gizmos.DrawLine(center + offset - side2 * radius,
                        center - offset - side2 * radius);
    }
}
