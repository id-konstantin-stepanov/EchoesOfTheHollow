using UnityEngine;
using Zenject;

[RequireComponent(typeof(CharacterController))]
public class PlayerGravity : MonoBehaviour
{
    [Header("Gravity")]
    [SerializeField] private float _gravity = -9.81f;

    private float _verticalVelocity;
    private CharacterController _characterController;

    public float Gravity => _gravity;
    public float VerticalVelocity => _verticalVelocity;
    

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
    }

    private void Update()
    {
        ApplyGravity();
    }

    private void ApplyGravity()
    {
        bool touchingAnySurface = _characterController.isGrounded;
        if (touchingAnySurface && _verticalVelocity < 0f)
        {
            _verticalVelocity = -2f;
            return;
        }
        _verticalVelocity += _gravity * Time.deltaTime;
        _characterController.Move(Vector3.up * _verticalVelocity * Time.deltaTime);
    }

    public void SetVelocity(float velocity)
    {
        _verticalVelocity = velocity;
    }
}