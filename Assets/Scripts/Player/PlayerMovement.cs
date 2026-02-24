using UnityEngine;

namespace Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Animator))]
    public class PlayerMovement : MonoBehaviour
    {
        private const int MinValue = 0;
        private const int RightDirection = 1;
        private const int LeftDirection = -1;

        private static readonly int IsMoveHash = Animator.StringToHash("IsMove");
    
        [SerializeField] private float _maxSpeed = 5f;
        [SerializeField] private float _acceleration = 10f;
        [SerializeField] private float _deceleration = 15f;

        private Rigidbody2D _rigidbody;
        private Animator _animator;
        private float _currentSpeed;
        private int _direction;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
            _animator = GetComponent<Animator>();
        }
    
        public void SetDirection(float inputAxis)
        {
            switch (inputAxis)
            {
                case > MinValue:
                    _animator.SetBool(IsMoveHash, true);
                    _direction = RightDirection;
                    Flip(inputAxis);
                    break;
                case < MinValue:
                    _animator.SetBool(IsMoveHash, true);
                    _direction = LeftDirection;
                    Flip(inputAxis);
                    break;
                default:
                    _animator.SetBool(IsMoveHash, false);
                    _direction = MinValue;
                    break;
            }
        }

        private void FixedUpdate()
        {
            float targetSpeed = _direction * _maxSpeed;
        
            float accelerationRate = _direction == MinValue ? _deceleration : _acceleration;
            
            _currentSpeed = Mathf.MoveTowards(
                _currentSpeed,
                targetSpeed,
                accelerationRate * Time.fixedDeltaTime);
        
            _rigidbody.velocity = new Vector2(_currentSpeed, _rigidbody.velocity.y);
        }
        
        private void Flip(float inputAxis)
        {
            if (inputAxis < 0)
            {
                transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            }
            else if (inputAxis > 0)
            {
                transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
            }
        }
    }
}