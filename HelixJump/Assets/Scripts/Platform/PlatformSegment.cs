using UnityEngine;

namespace HelixJump.Gameplay
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Rigidbody), typeof(Collider))]
    public sealed class PlatformSegment : MonoBehaviour
    {
        private const float UpwardScatter = 0.28f;
        private const float DebrisAngularSpeed = 4f;

        private Rigidbody _body;
        private Collider _surface;

        public Platform Owner { get; private set; }

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
            _surface = GetComponent<Collider>();
            Owner = GetComponentInParent<Platform>();
        }

        public void Scatter(float speed, Vector3 center, float lifetime)
        {
            if (_surface.isTrigger)
                return;

            Vector3 direction = _surface.bounds.center - center;
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.001f)
                direction = transform.forward;

            _surface.enabled = false;
            transform.SetParent(null, true);
            _body.isKinematic = false;
            _body.useGravity = true;
            _body.velocity = (direction.normalized + Vector3.up * UpwardScatter) * speed;
            _body.angularVelocity = Vector3.Cross(Vector3.up, direction.normalized) * DebrisAngularSpeed;
            Destroy(gameObject, lifetime);
        }
    }
}
