using UnityEngine;

/// <summary>
/// Klavye girdisi (eski Input Manager).
/// W/S: ileri-geri, A/D: sağ-sol, Q/E: dönüş, Space/LeftShift: yüksel-alçal.
/// </summary>
public class KeyboardInput : MonoBehaviour, IDroneInput
{
    public float Pitch { get; private set; }
    public float Roll { get; private set; }
    public float Yaw { get; private set; }
    public float Throttle { get; private set; }

    private void Update()
    {
        Pitch = Input.GetAxisRaw("Vertical");
        Roll = Input.GetAxisRaw("Horizontal");
        Yaw = (Input.GetKey(KeyCode.E) ? 1f : 0f) - (Input.GetKey(KeyCode.Q) ? 1f : 0f);
        Throttle = (Input.GetKey(KeyCode.Space) ? 1f : 0f) - (Input.GetKey(KeyCode.LeftShift) ? 1f : 0f);
    }
}