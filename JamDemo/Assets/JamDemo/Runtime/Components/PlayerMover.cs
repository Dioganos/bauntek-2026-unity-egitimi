using UnityEngine;
using UnityEngine.InputSystem;

namespace JamDemo
{
    /// <summary>Input System "Move" aksiyonuyla (klavye + gamepad) CharacterController'ı yürütür.</summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMover : MonoBehaviour
    {
        [SerializeField] InputActionReference moveAction;
        [SerializeField, Min(0f)] float speed = 6f;
        [SerializeField] float gravity = -20f;
        [SerializeField, Min(0f)] float turnSpeed = 15f;

        CharacterController controller;
        InputAction action;
        float verticalVelocity;

        void Awake()
        {
            controller = GetComponent<CharacterController>();
            action = moveAction != null ? moveAction.action : InputSystem.actions?.FindAction("Player/Move");
        }

        void OnEnable()
        {
            action?.Enable();
        }

        void Update()
        {
            Vector2 input = action != null ? action.ReadValue<Vector2>() : Vector2.zero;
            Vector3 move = new Vector3(input.x, 0f, input.y);
            if (move.sqrMagnitude > 1f) move.Normalize();

            if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
            verticalVelocity += gravity * Time.deltaTime;

            controller.Move((move * speed + Vector3.up * verticalVelocity) * Time.deltaTime);

            if (move.sqrMagnitude > 0.01f)
            {
                Quaternion look = Quaternion.LookRotation(move);
                transform.rotation = Quaternion.Slerp(transform.rotation, look, turnSpeed * Time.deltaTime);
            }
        }
    }
}
