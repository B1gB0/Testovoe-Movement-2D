using UnityEngine;

namespace Player
{
    public class PlayerInput : MonoBehaviour
    {
        [SerializeField] private PlayerMovement movement;

        private void Update()
        {
            float inputAxis = Input.GetAxisRaw("Horizontal");
            movement.SetDirection(inputAxis);
        }
    }
}