using System.Collections;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Camera Move Properties")]
    [SerializeField]
    private Transform _target;
    [SerializeField]
    private Transform _nextTarget;
    [SerializeField]
    private Vector3 _offset;
    [SerializeField]
    [Range(0.01f, 1f)]
    private float _smoothTime = 0.8f;
    [SerializeField]
    private float _delayTimeWhenChangeOffset = 0.5f;
    private Vector3 _velocity = Vector3.zero;

    [Header("Limit Camera Area")]
    [SerializeField]
    private Vector2 _yLimit;

    // Move Camera immediately to Target and Change Target after 1s
    private void Awake()
    {
        MoveCamera(new Vector3(1f, 0f, -10f), 0.01f);
        StartCoroutine(ChangeTarget());
    }

    // Change Target to Next Target after 1s and Setup Target when change
    private IEnumerator ChangeTarget()
    {
        yield return new WaitForSeconds(1f);
        _target = _nextTarget;
        SetupTargetWhenChange();
    }

    // Camera follow target time by time
    private void Update()
    {
        MoveCamera(_offset, _smoothTime);
    }

    // Move Camera to Target and Limit y axis 
    private void MoveCamera(Vector3 offset, float smoothTime)
    {
        Vector3 desiredPosition = _target.position + offset;
        // Limit y of desired position
        desiredPosition = new Vector3(desiredPosition.x, Mathf.Clamp(desiredPosition.y, _yLimit.x, _yLimit.y), desiredPosition.z);
        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref _velocity, smoothTime);
    }

    // Move Camera to Center of Next Target and After 1s Change to Center of Two Target
    private void SetupTargetWhenChange()
    {
        // Assign old value after seconds
        StartCoroutine(ChangeOffsetAfterSeconds(_offset, _smoothTime));
        // Assign new value now
        _offset = new Vector3(1f, 0f, -10f);
        _smoothTime = 0.3f;
    }

    // Change offset and smoothTime after seconds
    IEnumerator ChangeOffsetAfterSeconds(Vector3 offset, float smoothTime)
    {
        yield return new WaitForSeconds(_delayTimeWhenChangeOffset);
        _offset = offset;
        _smoothTime = smoothTime;
    }

}
