using UnityEngine;

public class TopDownCameraFollow : MonoBehaviour
{
    [SerializeField]
    private Transform target;

    [SerializeField]
    private Vector3 offset = new Vector3(0f, 0f, -10f);

    [SerializeField]
    private float smoothTime = 0.12f;

    [SerializeField]
    private float zoomSpeed = 6f;

    [SerializeField]
    private float minZoom = 2f;

    [SerializeField]
    private float maxZoom = 15f;

    private Vector3 positionVelocity;
    private float zoomVelocity;

    public Transform Target { get => target; set => target = value; }
    public Vector3 Offset { get => offset; set => offset = value; }
    public float SmoothTime { get => smoothTime; set => smoothTime = Mathf.Max(0.01f, value); }

    private void Update()
    {
        Camera camera = GetComponent<Camera>();
        if (camera == null || !camera.orthographic)
            return;

        float zoomInput = InputHandler.GetZoomInput();
        if (Mathf.Abs(zoomInput) > 0.1f)
        {
            float targetZoom = Mathf.Clamp(camera.orthographicSize - zoomInput * zoomSpeed * Time.deltaTime, minZoom, maxZoom);
            camera.orthographicSize = Mathf.SmoothDamp(camera.orthographicSize, targetZoom, ref zoomVelocity, smoothTime);
        }
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        Vector3 desiredPosition = target.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref positionVelocity, smoothTime);
    }
}
