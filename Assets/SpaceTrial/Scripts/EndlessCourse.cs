using UnityEngine;

public class EndlessCourse : MonoBehaviour
{
    [SerializeField] private CheckpointRing gate;
    [SerializeField] private Transform runway, guidance;
    [SerializeField] private Transform[] scenery;

    private const float Spacing = 40f;
    private const int PoolSize = 10;
    private const int Behind = 2;
    private readonly CheckpointRing[] gates = new CheckpointRing[PoolSize];
    private readonly Transform[] sections = new Transform[PoolSize];
    private readonly Transform[] lines = new Transform[PoolSize];
    private System.Random random;
    private Vector3 lastPosition;

    public CheckpointRing Target(int passed) => gates[passed % PoolSize];

    public void Begin()
    {
        if (!gates[0])
        {
            for (int i = 0; i < PoolSize; i++)
            {
                sections[i] = Instantiate(runway, transform);
                Instantiate(scenery[i % scenery.Length], sections[i], false);
                gates[i] = Instantiate(gate, transform);
                lines[i] = Instantiate(guidance, transform);
            }
        }

        random = new System.Random();
        lastPosition = Vector3.zero;
        // İlk iki parça kalkış noktasının gerisinde kalır.
        for (int i = -Behind; i < PoolSize - Behind; i++) Place(i);
        Target(0).SetState(true);
    }

    public void Advance(int passed)
    {
        Target(passed - 1).SetState(false, true);
        Place(passed + PoolSize - Behind - 1);
        Target(passed).SetState(true);
    }

    private void Place(int index)
    {
        int slot = (index + PoolSize) % PoolSize;
        float z = 26 + index * Spacing;
        sections[slot].localPosition = new Vector3(0, 0, z);
        var ring = gates[slot];
        var line = lines[slot];
        ring.gameObject.SetActive(index >= 0);
        line.gameObject.SetActive(index >= 0);
        if (index < 0) return;

        float difficulty = Mathf.Clamp01(index / 45f);
        float width = Mathf.Lerp(7, 15, difficulty);
        float x = (float)(random.NextDouble() * 2 - 1) * width;
        float y = 8 + (float)random.NextDouble() * Mathf.Lerp(6, 14, difficulty);
        var position = index == 0 ? new Vector3(0, 7, z) : new Vector3(x, y, z);
        ring.transform.localPosition = position;
        ring.transform.localScale = Vector3.one * Mathf.Lerp(1, 0.76f, difficulty);
        ring.SetState(false);

        Vector3 direction = Vector3.ProjectOnPlane(position - lastPosition, Vector3.up);
        line.localPosition = Vector3.ProjectOnPlane(lastPosition, Vector3.up);
        line.localRotation = Quaternion.LookRotation(direction);
        line.localScale = new Vector3(1, 1, direction.magnitude / 38.484f);
        lastPosition = position;
    }
}