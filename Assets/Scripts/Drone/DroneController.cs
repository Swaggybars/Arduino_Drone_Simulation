using UnityEngine;

/// <summary>
/// Basitleştirilmiş drone hareketi.
/// - Fizik: kök nesnedeki Rigidbody, hız hedefe doğru yumuşakça yaklaşır (yerçekimi kapalı, sabit hover).
/// - Dönüş (yaw): sadece Y ekseni, kök nesne üzerinde.
/// - Görsel eğim (pitch/roll): sadece 'model' çocuk nesnesine uygulanır, fiziği etkilemez.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class DroneController : MonoBehaviour
{
    [Header("Referanslar")]
    [Tooltip("IDroneInput uygulayan bir bileşen (örn. KeyboardInput)")]
    [SerializeField] private MonoBehaviour inputSource;
    [Tooltip("Drone'un görsel modeli (kökün çocuğu). Eğim buna uygulanır.")]
    [SerializeField] private Transform model;

    [Header("Hareket")]
    [SerializeField] private float maxHorizontalSpeed = 22f;
    public float MaxHorizontalSpeed => maxHorizontalSpeed;
    [SerializeField] private float climbSpeed = 10f;
    [SerializeField] private float yawSpeed = 160f;      // derece/sn
    [Tooltip("Büyük değer = daha çevik, küçük değer = daha ağır")]
    [SerializeField] private float acceleration = 12f;
    [SerializeField] private float braking = 16f;

    [Header("Görsel eğim")]
    [SerializeField] private float maxTiltAngle = 35f;
    [SerializeField] private float tiltSmoothing = 16f;

    private Rigidbody rb;
    private IDroneInput input;
    private float yaw;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        input = inputSource as IDroneInput;
        if (input == null)
        {
            Debug.LogError("DroneController: 'inputSource' IDroneInput uygulayan bir bileşen olmalı.", this);
        }

        yaw = rb.rotation.eulerAngles.y;
    }

    public void ResetFlight(Vector3 position, Quaternion rotation)
    {
        rb.position = position;
        rb.rotation = rotation;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        yaw = rotation.eulerAngles.y;
        if (model != null) model.localRotation = Quaternion.identity;
    }

    private void FixedUpdate()
    {
        if (input == null) return;

        // Dönüş
        yaw += input.Yaw * yawSpeed * Time.fixedDeltaTime;
        Quaternion yawRotation = Quaternion.Euler(0f, yaw, 0f);
        rb.MoveRotation(yawRotation);

        // Hedef hız: yatay (drone'un baktığı yöne göre) + dikey
        Vector3 horizontal = yawRotation * new Vector3(input.Roll, 0f, input.Pitch);
        horizontal = Vector3.ClampMagnitude(horizontal, 1f) * maxHorizontalSpeed;
        Vector3 targetVelocity = horizontal + Vector3.up * (input.Throttle * climbSpeed);

        // Kare hızından bağımsız yumuşak geçiş
        float response = targetVelocity.sqrMagnitude < 0.001f ? braking : acceleration;
        float t = 1f - Mathf.Exp(-response * Time.fixedDeltaTime);
        rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, targetVelocity, t);
    }

    private void Update()
    {
        if (input == null || model == null) return;

        // Pitch ileri = burun aşağı (+X), roll sağa = sağa yatma (-Z)
        Quaternion targetTilt = Quaternion.Euler(
            input.Pitch * maxTiltAngle,
            0f,
            -input.Roll * maxTiltAngle);

        float t = 1f - Mathf.Exp(-tiltSmoothing * Time.deltaTime);
        model.localRotation = Quaternion.Slerp(model.localRotation, targetTilt, t);
    }
}