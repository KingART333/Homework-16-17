using UnityEngine;
using static UnityEditor.Progress;

public class Player : MonoBehaviour
{
    [SerializeField] private Transform _camera;

    private string _horizontalAxisName = "Horizontal";
    private string _verticalAxisName = "Vertical";

    [SerializeField] private float _speed;
    [SerializeField] private float _rotationSpeed;


    private CharacterController _characterController;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
    }

    private void Update()
    {
        float horizontal = Input.GetAxisRaw(_horizontalAxisName);
        float vertical = Input.GetAxisRaw(_verticalAxisName);

        Vector3 forward = _camera.forward;
        Vector3 right = _camera.right;

        forward.y = 0;
        right.y = 0;

        forward.Normalize();
        right.Normalize();

        Vector3 direction = forward * vertical + right * horizontal;

        if (direction.magnitude > 1)
            direction.Normalize();

        ProcessMoveTo(direction);

        ProcessRotateTo(direction);
    }

    private void ProcessMoveTo(Vector3 direction)
    {
        _characterController.Move(direction * _speed * Time.deltaTime);
    }

    private void ProcessRotateTo(Vector3 direction)
    {
        if (direction == Vector3.zero)
            return;

        Quaternion lookRotation = Quaternion.LookRotation(direction);
        float step = _rotationSpeed * Time.deltaTime;

        transform.rotation = Quaternion.RotateTowards(transform.rotation, lookRotation, step);

    }

}

