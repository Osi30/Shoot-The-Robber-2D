using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    [SerializeField]
    private Vector2 _moveInput;
    [SerializeField]
    private Transform _shootingPosition;
    [SerializeField]
    private GameObject _bullet;
    private PlayerInput _playerInput;
    private Vector2 _moveDirection;

    private void Awake()
    {
        _playerInput = GetComponent<PlayerInput>();
    }

    private void OnEnable()
    {
        _playerInput.actions["Rotate"].Enable();
        _playerInput.actions["Rotate"].canceled += _ => OnCancle();
    }

    private void OnDisable()
    {
        _playerInput.actions["Rotate"].canceled -= _ => OnCancle();
        _playerInput.actions["Rotate"].Disable();
    }

    private void Update()
    {
        _moveInput = _playerInput.actions["Rotate"].ReadValue<Vector2>();
        _moveDirection = _moveInput.normalized;
        if (Convert.ToBoolean(_moveDirection.magnitude))
        {
            Rotate();
        }
    }

    //private void OnMoveStart()
    //{
    //    Debug.Log("start");
    //}

    //private void OnPerform()
    //{
    //    Debug.Log("perform");
    //}

    private void OnCancle()
    {
        AudioManager.Instance.PlaySFX("GunShot");
        Shoot();
    }

    private void Rotate()
    {
        float angle = Mathf.Atan2(_moveDirection.y, _moveDirection.x) * Mathf.Rad2Deg;
        transform.parent.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    private void Shoot()
    {
        if (_bullet != null)
        {
            GameObject bullet = Instantiate(_bullet, _shootingPosition.position, transform.parent.rotation);
            bullet.SetActive(true);
        }
    }

}
