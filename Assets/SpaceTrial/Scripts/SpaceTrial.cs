using System;
using UnityEngine;
using Unity.Cinemachine;

public enum RaceMode { Circuit, Endless, TimeAttack }
public enum RaceState { Menu, Flying, Paused, Results }

public class SpaceTrial : MonoBehaviour
{
    [SerializeField] private DroneController drone;
    [SerializeField] private CinemachineCamera followCamera;
    [SerializeField] private Transform circuit;
    [SerializeField] private CircuitHalf outbound;
    [SerializeField] private EndlessCourse endless;
    [SerializeField] private float speedFov = 85;

    private Rigidbody body;
    private CheckpointRing[] rings;
    private double[] splits;
    private Vector3 start, previous;
    private Quaternion heading;
    private double lapStart, deadline;
    private float idleFov;
    private const double TimeLimit = 30;

    public RaceRecords Records { get; private set; }
    public RaceMode Mode { get; private set; }
    public RaceState State { get; private set; }
    public int Passed { get; private set; }
    public int Total => rings.Length;
    public int Lap { get; private set; }
    public double Seconds { get; private set; }
    public double LastLap { get; private set; }
    public double? Delta { get; private set; }
    public bool NewRecord { get; private set; }
    public bool Started { get; private set; }
    public float Bonus { get; private set; }
    public float Speed => body.linearVelocity.magnitude;
    public CheckpointRing Target => Mode == RaceMode.Endless ? endless.Target(Passed) : rings[Passed % Total];
    public bool Missed => Target.transform.InverseTransformPoint(body.position).z >= 0;
    public Vector3 ToGate => Quaternion.Inverse(body.rotation) * (Target.transform.position - body.position);

    private void Start()
    {
        body = drone.GetComponent<Rigidbody>();
        start = body.position;
        heading = body.rotation;
        idleFov = followCamera.Lens.FieldOfView;
        rings = outbound.Build();
        splits = new double[Total];
        Records = RaceRecords.Load(Total);
        Menu();
    }

    private void Update()
    {
        if (State == RaceState.Menu) return;
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (State == RaceState.Results) Menu();
            else Pause();
        }
        else if (Input.GetKeyDown(KeyCode.R)) Restart();

        if (State != RaceState.Flying) return;
        float speed = Vector3.ProjectOnPlane(body.linearVelocity, Vector3.up).magnitude;
        float fov = Mathf.Lerp(idleFov, speedFov, speed / drone.MaxHorizontalSpeed);
        followCamera.Lens.FieldOfView = Mathf.Lerp(followCamera.Lens.FieldOfView, fov,
            1 - Mathf.Exp(-6 * Time.deltaTime));
    }

    public void Pause()
    {
        if (State != RaceState.Flying && State != RaceState.Paused) return;
        State = State == RaceState.Paused ? RaceState.Flying : RaceState.Paused;
        Time.timeScale = State == RaceState.Paused ? 0 : 1;
    }

    private void OnDisable()
    {
        if (State == RaceState.Paused || State == RaceState.Results) Time.timeScale = 1;
    }

    public void Menu() => ResetRun(RaceMode.Circuit, RaceState.Menu);
    public void Play(RaceMode mode) => ResetRun(mode, RaceState.Flying);
    public void Restart() => Play(Mode);

    private void ResetRun(RaceMode mode, RaceState state)
    {
        Time.timeScale = 1;
        Mode = mode;
        State = state;
        drone.enabled = state == RaceState.Flying;
        drone.ResetFlight(start, heading);
        followCamera.Lens.FieldOfView = idleFov;
        followCamera.GetComponent<CinemachineRotationComposer>().Composition.ScreenPosition.x =
            state == RaceState.Menu ? 0.18f : 0;
        followCamera.PreviousStateIsValid = false;
        previous = start;
        Passed = 0;
        Lap = 1;
        Started = NewRecord = false;
        Seconds = mode == RaceMode.TimeAttack ? TimeLimit : 0;
        LastLap = Bonus = 0;
        Delta = null;
        circuit.gameObject.SetActive(mode != RaceMode.Endless);
        endless.gameObject.SetActive(mode == RaceMode.Endless);
        if (mode == RaceMode.Endless) endless.Begin();
        else RefreshLights();
    }

    private void FixedUpdate()
    {
        if (State != RaceState.Flying) return;
        Vector3 current = body.position;
        double now = Time.fixedTimeAsDouble;
        if (!Started && Mode != RaceMode.Circuit && (current - start).sqrMagnitude > 0.000001f)
        {
            Started = true;
            lapStart = now - Time.fixedDeltaTime;
            deadline = lapStart + TimeLimit;
        }

        if (Target.Crossed(previous, current, out float fraction))
        {
            double crossing = now - (1 - fraction) * Time.fixedDeltaTime;
            if (Mode == RaceMode.Circuit) CrossCircuit(crossing);
            else if (Mode == RaceMode.Endless) endless.Advance(++Passed);
            else if (crossing < deadline)
            {
                Bonus = Mathf.Max(0.65f, 2.5f - Passed * 0.05f);
                deadline += Bonus;
                Passed++;
                RefreshLights();
            }
        }
        previous = current;
        if (!Started) return;
        Seconds = Mode == RaceMode.TimeAttack ? Math.Max(0, deadline - now) : now - lapStart;
        if (Mode == RaceMode.TimeAttack && Seconds <= 0 ||
            Mode == RaceMode.Endless && current.z > Target.transform.position.z + 6)
        {
            NewRecord = Records.SaveScore(Mode, Passed);
            State = RaceState.Results;
            Time.timeScale = 0;
        }
    }

    // İlk geçiş uçan start. Sonraki turlar aynı kapıda kesintisiz başlar.
    private void CrossCircuit(double crossing)
    {
        if (Started)
        {
            int index = (Passed - 1) % Total;
            splits[index] = crossing - lapStart;
            Delta = Records.BestLap > 0 ? Records.Delta(index, splits[index]) : null;
            if (index == Total - 1)
            {
                LastLap = splits[index];
                NewRecord = Records.SaveLap(splits);
                Lap++;
                lapStart = crossing;
            }
            else NewRecord = false;
        }
        else
        {
            Started = true;
            lapStart = crossing;
        }
        Passed++;
        RefreshLights();
    }

    private void RefreshLights()
    {
        int target = Passed % Total;
        bool finish = Mode == RaceMode.Circuit && Started && target == 0;
        for (int i = 0; i < Total; i++)
            rings[i].SetState(i == target, i < target || finish, finish);
    }
}