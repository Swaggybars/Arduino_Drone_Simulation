using UnityEngine;

// Aynı uzay limanını ters yönde ikinci kez kullanarak iki virajı birleştirir.
public class CircuitHalf : MonoBehaviour
{
    [SerializeField] private CheckpointRing[] rings;
    [SerializeField] private Vector3 returnOrigin = new Vector3(216, 0, 530);

    public CheckpointRing[] Build()
    {
        var back = Instantiate(this, returnOrigin, Quaternion.Euler(0, 180, 0), transform.parent);
        back.name = "Return";
        var route = new CheckpointRing[rings.Length * 2];
        rings.CopyTo(route, 0);
        back.rings.CopyTo(route, rings.Length);
        return route;
    }
}