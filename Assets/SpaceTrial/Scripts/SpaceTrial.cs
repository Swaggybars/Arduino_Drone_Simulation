using UnityEngine;
using Unity.Cinemachine;

public class SpaceTrial : MonoBehaviour
{
    [SerializeField] private DroneController drone;
    [SerializeField] private CinemachineCamera followCamera;
    [SerializeField] private CheckpointRing[] rings;

    private Rigidbody body;
    private Vector3 start, previous;
    private Quaternion heading;
    private double startTime;
    private bool started;

    public int Passed { get; private set; }
    public int Total => rings.Length;
    public bool Finished => Passed == Total;
    public double Seconds { get; private set; }
    public double Best { get; private set; }
    public bool Missed => !Finished && rings[Passed].transform.InverseTransformPoint(body.position).z >= 0;

    private void Start()
    {
        body = drone.GetComponent<Rigidbody>();
        start = previous = body.position;
        heading = body.rotation;
        RefreshLights();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R)) Restart();
    }

    public void Restart()
    {
        drone.ResetFlight(start, heading);
        followCamera.PreviousStateIsValid = false;
        previous = start;
        Passed = 0;
        started = false;
        Seconds = 0;
        RefreshLights();
    }

    private void FixedUpdate()
    {
        if (Finished) return;

        Vector3 current = body.position;
        if (!started)
        {
            if ((current - start).sqrMagnitude < 0.000001f) return;
            started = true;
            startTime = Time.fixedTimeAsDouble - Time.fixedDeltaTime;
        }

        Seconds = Time.fixedTimeAsDouble - startTime;
        if (rings[Passed].Crossed(previous, current, out float fraction))
        {
            Passed++;
            RefreshLights();
            if (Finished)
            {
                Seconds -= (1f - fraction) * Time.fixedDeltaTime;
                if (Best == 0 || Seconds < Best) Best = Seconds;
            }
        }
        previous = current;
    }

    private void RefreshLights()
    {
        for (int i = 0; i < Total; i++) rings[i].SetState(i, Passed, Total);
    }
}