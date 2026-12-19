using UnityEngine;

public class CheckpointRing : MonoBehaviour
{
    [SerializeField] private MeshRenderer lightBand;
    [SerializeField] private Material upcoming, active, finish, passed;
    [SerializeField, Min(0.1f)] private float innerRadius = 6f;

    public void SetState(int index, int target, int count)
    {
        lightBand.sharedMaterial = index < target ? passed :
            index == target ? (index == count - 1 ? finish : active) : upcoming;
    }

    // Drone merkezi, halkanın yerel -Z tarafından +Z tarafına geçmeli.
    // İki fizik adımı arasındaki kesişimi hesaplayarak hızlı geçişleri de yakala.
    public bool Crossed(Vector3 previous, Vector3 current, out float fraction)
    {
        Vector3 a = transform.InverseTransformPoint(previous);
        Vector3 b = transform.InverseTransformPoint(current);
        fraction = 0f;
        if (a.z >= 0f || b.z < 0f) return false;

        fraction = -a.z / (b.z - a.z);
        Vector3 hit = Vector3.LerpUnclamped(a, b, fraction);
        return hit.x * hit.x + hit.y * hit.y < innerRadius * innerRadius;
    }
}