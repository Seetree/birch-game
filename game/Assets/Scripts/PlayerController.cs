namespace Birch.Game
{
    using UnityEngine;
    using UnityEngine.InputSystem;

    /// <summary>
    /// Moves the player across the horizontal plane from the Input System's
    /// Player/Move action. Velocity-based so the graybox walls stop the run.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] InputActionAsset actions;
        [SerializeField] float moveSpeed = 6f;

        Rigidbody body;
        InputAction move;

        void Awake()
        {
            body = GetComponent<Rigidbody>();
            if (actions != null)
            {
                var playerMap = actions.FindActionMap("Player");
                foreach (var action in playerMap.actions)
                {
                    if (action.name == "Move")
                    {
                        move = action;
                        break;
                    }
                }

                move?.Enable();
            }
        }

        void Update()
        {
            if (move == null)
            {
                return;
            }

            Vector2 input = move.ReadValue<Vector2>();
            Vector3 velocity = body.linearVelocity;
            velocity.x = input.x * moveSpeed;
            velocity.z = input.y * moveSpeed;
            body.linearVelocity = velocity;
        }
    }
}