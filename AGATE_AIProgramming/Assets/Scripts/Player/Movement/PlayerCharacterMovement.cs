using UnityEngine;

public class PlayerCharacterMovement : MonoBehaviour
{
    [SerializeField]
    private float _walkSpeed = 1f;

    [SerializeField]
    private float _sprintSpeed = 2f;

    [SerializeField]
    private float _acceleration = 0.5f;

    [SerializeField]
    private float _gravityScale = 1f;

    [SerializeField]
    private CharacterController _characterController;

    private Vector3 _movementDirection;
    private Vector3 _velocityXZ;
    private float _velocityY;

    private bool _isGrounded;
    private bool _isSprint;

    private float _currentSpeed;

    public bool IsSprint => _isSprint;

    private void Awake()
    {
        _currentSpeed = _walkSpeed;

        if (_characterController == null)
        {
            _characterController = GetComponent<CharacterController>();
        }
    }

    private void Update()
    {
        CheckIsGrounded();
        CalculateAcceleration();
        ResetVelocityY();
        Move();
    }

    public void SetMoveDirection(Vector2 inputDirection)
    {
        _movementDirection = new Vector3(
            inputDirection.x,
            0f,
            inputDirection.y
        );
    }

    public void SetSprint(bool isSprint)
    {
        _isSprint = isSprint;
    }

    private void Move()
    {
        CalculateVelocityXZ();
        CalculateVelocityY();

        Vector3 velocity = new Vector3(
            _velocityXZ.x,
            _velocityY,
            _velocityXZ.z
        );

        _characterController.Move(
            velocity * Time.deltaTime
        );
    }

    private void CheckIsGrounded()
    {
        LayerMask groundLayer = LayerMask.GetMask("Ground");

        _isGrounded = Physics.CheckSphere(
            transform.position,
            0.5f,
            groundLayer
        );
    }

    private void CalculateAcceleration()
    {
        if (_movementDirection.magnitude > 0.01f)
        {
            if (_isSprint)
            {
                _currentSpeed += _acceleration * Time.deltaTime;
            }
            else
            {
                _currentSpeed -= _acceleration * Time.deltaTime;
            }

            _currentSpeed = Mathf.Clamp(
                _currentSpeed,
                _walkSpeed,
                _sprintSpeed
            );
        }
        else
        {
            _currentSpeed = 0f;
        }
    }

    private void CalculateVelocityXZ()
    {
        Transform cameraTransform = Camera.main.transform;

        Vector3 xDirection =
            _movementDirection.x * cameraTransform.right;

        Vector3 zDirection =
            _movementDirection.z * cameraTransform.forward;

        Vector3 direction = xDirection + zDirection;
        direction.y = 0f;

        if (_movementDirection.magnitude > 0.01f)
        {
            _velocityXZ =
                direction.normalized * _currentSpeed;
        }
        else
        {
            _velocityXZ = Vector3.zero;
        }
    }

    private void CalculateVelocityY()
    {
        _velocityY +=
            Physics.gravity.y *
            _gravityScale *
            Time.deltaTime;
    }

    private void ResetVelocityY()
    {
        if (_isGrounded && _velocityY < 0)
        {
            _velocityY = -2f;
        }
    }
}