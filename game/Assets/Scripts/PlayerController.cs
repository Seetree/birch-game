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
        RunController run;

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

        void Start()
        {
            run = FindAnyObjectByType<RunController>();
        }

        void Update()
        {
            if (move == null)
            {
                return;
            }

            ApplyMovement(move.ReadValue<Vector2>());
        }

        /// <summary>
        /// Applies a movement vector, but only while a run is in progress, so
        /// the player stays put at the spawn point until the run starts.
        /// </summary>
        public void ApplyMovement(Vector2 input)
        {
            Vector3 velocity = body.linearVelocity;

            if (run == null || !run.IsRunning)
            {
                velocity.x = 0f;
                velocity.z = 0f;
                body.linearVelocity = velocity;
                return;
            }

            velocity.x = input.x * moveSpeed;
            velocity.z = input.y * moveSpeed;
            body.linearVelocity = velocity;
        }
    }
}