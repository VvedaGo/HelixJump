using UnityEngine;

namespace HelixJump.Gameplay
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Rigidbody))]
    public sealed class TowerRotation : MonoBehaviour
    {
        private const float PointerDegreesPerScreen = 90f;
        private const float KeyboardDegreesPerSecond = 45f;
        private const int LeftMouseButton = 0;

        [SerializeField, Min(0.1f)] private float _rotateSpeed = 4f;

        private Rigidbody _body;
        private float _pendingDegrees;
        private float _lastMouseX;
        private bool _dragging;

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
            _body.isKinematic = true;
            _body.interpolation = RigidbodyInterpolation.Interpolate;
        }

        private void Update()
        {
            float pointerDelta = ReadPointerDelta();
            float screenWidth = Mathf.Max(Screen.width, 1);
            _pendingDegrees += pointerDelta / screenWidth * PointerDegreesPerScreen * _rotateSpeed;

            float keyboard = (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D) ? 1f : 0f)
                - (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A) ? 1f : 0f);
            _pendingDegrees += keyboard * KeyboardDegreesPerSecond * _rotateSpeed * Time.deltaTime;
        }

        private void FixedUpdate()
        {
            if (Mathf.Approximately(_pendingDegrees, 0f))
                return;

            _body.MoveRotation(_body.rotation * Quaternion.Euler(0f, _pendingDegrees, 0f));
            _pendingDegrees = 0f;
        }

        private void OnDisable()
        {
            _pendingDegrees = 0f;
            _dragging = false;
        }

        private float ReadPointerDelta()
        {
            if (Input.touchCount > 0)
            {
                _dragging = false;
                Touch touch = Input.GetTouch(0);
                return touch.phase == TouchPhase.Moved ? touch.deltaPosition.x : 0f;
            }

            if (!Input.GetMouseButton(LeftMouseButton))
            {
                _dragging = false;
                return 0f;
            }

            float mouseX = Input.mousePosition.x;
            float delta = _dragging ? mouseX - _lastMouseX : 0f;
            _dragging = true;
            _lastMouseX = mouseX;
            return delta;
        }
    }
}
