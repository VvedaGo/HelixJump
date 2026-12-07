using UnityEngine;

namespace HelixJump.Gameplay
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Ball), typeof(Rigidbody))]
    public sealed class BallJumper : MonoBehaviour
    {
        private const float GroundNormalThreshold = 0.35f;
        private const float UpwardVelocityTolerance = 0.15f;

        [SerializeField, Min(0.1f)] private float _jumpForce = 5f;

        private Ball _ball;
        private Rigidbody _body;

        private void Awake()
        {
            _ball = GetComponent<Ball>();
            _body = GetComponent<Rigidbody>();
        }

        private void OnCollisionEnter(Collision collision)
        {
            HandleLanding(collision);
        }

        private void OnCollisionStay(Collision collision)
        {
            HandleLanding(collision);
        }

        private void HandleLanding(Collision collision)
        {
            if (_body.isKinematic || !collision.collider.TryGetComponent(out PlatformSegment segment))
                return;

            for (int i = 0; i < collision.contactCount; i++)
            {
                if (collision.GetContact(i).normal.y <= GroundNormalThreshold)
                    continue;

                if (segment.Owner is FinishPlatform)
                {
                    _ball.NotifyFinish();
                }
                else if (_body.velocity.y <= UpwardVelocityTolerance)
                {
                    Vector3 velocity = _body.velocity;
                    velocity.y = _jumpForce;
                    _body.velocity = velocity;
                }

                return;
            }
        }
    }
}
