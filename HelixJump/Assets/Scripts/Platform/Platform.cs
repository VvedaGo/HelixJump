using UnityEngine;
using UnityEngine.Serialization;

namespace HelixJump.Gameplay
{
    [DisallowMultipleComponent]
    public class Platform : MonoBehaviour
    {
        [FormerlySerializedAs("_bounceForce")]
        [SerializeField, Min(0f)] private float _scatterSpeed = 2.5f;
        [SerializeField, Min(0.1f)] private float _debrisLifetime = 1.6f;

        private PlatformSegment[] _segments;
        private bool _broken;

        private void Awake()
        {
            _segments = GetComponentsInChildren<PlatformSegment>();
        }

        public void Break()
        {
            if (_broken)
                return;

            _broken = true;
            foreach (PlatformSegment segment in _segments)
                segment.Scatter(_scatterSpeed, transform.position, _debrisLifetime);

            Destroy(gameObject);
        }
    }
}
