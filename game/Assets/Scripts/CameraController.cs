using UnityEngine;
using UnityEngine.InputSystem;

namespace Birch.Game
{
    /// <summary>
    /// Angled top-down follow camera. Keeps a fixed pitch over the target
    /// and zooms along the view axis with the mouse scroll wheel, so the
    /// whole graybox map is in frame by default and the player can zoom in.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class CameraController : MonoBehaviour
    {
        [SerializeField] private float pitchDegrees = 55f;
        [SerializeField] private float distance = 34f;
        [SerializeField] private float minDistance = 10f;
        [SerializeField] private float maxDistance = 60f;
        [SerializeField] private float zoomSpeed = 3f;
        [SerializeField] private InputActionAsset actions;
        [SerializeField] private Transform target;

        private InputAction scrollAction;

        private void Awake()
        {
            if (target == null)
            {
                var player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    target = player.transform;
                }
            }

            if (actions == null)
            {
                return;
            }

            InputActionMap map = null;
            foreach (InputActionMap candidate in actions.actionMaps)
            {
                if (candidate.name == "UI")
                {
                    map = candidate;
                    break;
                }
            }

            if (map == null)
            {
                return;
            }

            foreach (InputAction action in map.actions)
            {
                if (action.name == "ScrollWheel")
                {
                    scrollAction = action;
                    break;
                }
            }

            scrollAction?.Enable();
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            float scroll = scrollAction != null ? scrollAction.ReadValue<Vector2>().y : 0f;
            distance = ClampDistance(distance - scroll * zoomSpeed, minDistance, maxDistance);

            Quaternion rotation = Quaternion.Euler(pitchDegrees, 0f, 0f);
            transform.rotation = rotation;
            transform.position = target.position + OffsetFor(pitchDegrees, distance);
        }

        public static float ClampDistance(float value, float min, float max)
        {
            return Mathf.Clamp(value, min, max);
        }

        public static Vector3 OffsetFor(float pitchDegrees, float distance)
        {
            Quaternion rotation = Quaternion.Euler(pitchDegrees, 0f, 0f);
            Vector3 forward = rotation * Vector3.forward;
            return forward * -distance;
        }
    }
}