
using UnityEngine;
using UnityEngine.InputSystem;

//[RequireComponent(typeof(Camera))]
public class TopDownCameraCntrl : MonoBehaviour
{
    [Header("Player Target")]

    //[SerializeField]
    private Transform target;

    [SerializeField]
    private Vector3 targetOffset = new Vector3(0f, 1f, 0f);

    [Header("Camera Settings")]

    [SerializeField, Range(10f, 85f)]
    private float cameraPitch = 55f;

    [SerializeField, Range(0f, 360f)]
    private float cameraYaw = 0f;

    //[SerializeField, Min(0.1f)]
    private float cameraDistance = 14f;

    [SerializeField, Range(20f, 90f)]
    private float fieldOfView = 45f;

    [SerializeField, Min(0f)]
    private float followSmoothTime = 0.1f;


    [Header("Zoom Settings")]

    [SerializeField]
    private bool enableZoom = true;

    [SerializeField, Min(0.1f)]
    private float minZoomDistance = 6f;

    [SerializeField, Min(0.1f)]
    private float maxZoomDistance = 20f;

    [SerializeField, Min(0f)]
    private float zoomSpeed = 1.5f;

    [SerializeField, Min(0f)]
    private float zoomSmoothTime = 0.15f;


    private Camera mainCamera;

    private Vector3 followPosition;
    private Vector3 followVelocity;

    private float targetDistance;
    private float currentDistance;
    private float zoomVelocity;


    private void Start()
    {
        mainCamera = GetComponent<Camera>();

        mainCamera.orthographic = false;
        mainCamera.fieldOfView = fieldOfView;

        targetDistance = Mathf.Clamp(
            cameraDistance,
            minZoomDistance,
            maxZoomDistance
        );

        currentDistance = targetDistance;

        //if (target == null)
        //{
          //  Debug.LogWarning("Camera target not assigned.", this);
           // enabled = false;
           // return;
        //}

        SnapToTarget();
    }


    private void Update()
    {
        ReadZoomInput();
    }


    private void LateUpdate()
    {
        if (target == null)
            return;

        UpdateFollowPosition();
        UpdateZoom();
        UpdateCameraTransform();
    }


    private void UpdateFollowPosition()
    {
        Vector3 desiredPosition =
            target.position + targetOffset;

        if (followSmoothTime <= 0f)
        {
            followPosition = desiredPosition;
            followVelocity = Vector3.zero;
            return;
        }

        followPosition = Vector3.SmoothDamp(
            followPosition,
            desiredPosition,
            ref followVelocity,
            followSmoothTime
        );
    }


    private void ReadZoomInput()
    {
        if (!enableZoom || Mouse.current == null)
            return;

        float scroll = Mouse.current.scroll.ReadValue().y;

        if (!Mathf.Approximately(scroll, 0f))
        {
            targetDistance -= Mathf.Sign(scroll) * zoomSpeed;

            targetDistance = Mathf.Clamp(
                targetDistance,
                minZoomDistance,
                maxZoomDistance
            );
        }
    }


    private void UpdateZoom()
    {
        if (zoomSmoothTime <= 0f)
        {
            currentDistance = targetDistance;
            zoomVelocity = 0f;
            return;
        }

        currentDistance = Mathf.SmoothDamp(
            currentDistance,
            targetDistance,
            ref zoomVelocity,
            zoomSmoothTime
        );
    }


    private void UpdateCameraTransform()
    {
        Quaternion rotation = Quaternion.Euler(
            cameraPitch,
            cameraYaw,
            0f
        );

        Vector3 offset = rotation * new Vector3(
            0f,
            0f,
            -currentDistance
        );

        transform.SetPositionAndRotation(
            followPosition + offset,
            rotation
        );

        mainCamera.fieldOfView = fieldOfView;
    }

    public void SetTarget(Transform target)
    {
        this.target = target;
        SnapToTarget();
    }

    public void SnapToTarget()
    {
        if (target == null)
            return;

        followPosition = target.position + targetOffset;
        followVelocity = Vector3.zero;

        UpdateCameraTransform();
    }


    public void SetZoomDistance(float distance)
    {
        targetDistance = Mathf.Clamp(
            distance,
            minZoomDistance,
            maxZoomDistance
        );
    }


    public void ResetZoom()
    {
        SetZoomDistance(cameraDistance);
    }


    private void OnValidate()
    {
        minZoomDistance = Mathf.Max(0.1f, minZoomDistance);

        maxZoomDistance = Mathf.Max(
            minZoomDistance,
            maxZoomDistance
        );

        cameraDistance = Mathf.Clamp(
            cameraDistance,
            minZoomDistance,
            maxZoomDistance
        );
    }
}
