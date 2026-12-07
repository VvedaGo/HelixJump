using UnityEngine;
using UnityEngine.Serialization;

namespace HelixJump.Gameplay
{
    [DisallowMultipleComponent]
    public sealed class BallTracking : MonoBehaviour
    {
        [SerializeField] private TowerBuilder _tower;
        [FormerlySerializedAs("_directionOffSet")]
        [SerializeField] private Vector3 _directionOffset = new Vector3(0f, -0.4f, 0f);
        [FormerlySerializedAs("_lenght")]
        [SerializeField, Min(0.1f)] private float _distance = 7f;
        [SerializeField, Min(0.01f)] private float _followSmoothTime = 0.08f;

        private Transform _ball;
        private Transform _beam;
        private float _lowestY;
        private Vector3 _velocity;

        private void Start()
        {
            if (_tower == null || _tower.PlayerBall == null || _tower.CenterBeam == null)
            {
                Debug.LogError("BallTracking needs a configured tower with a spawned ball.", this);
                enabled = false;
                return;
            }

            _ball = _tower.PlayerBall.transform;
            _beam = _tower.CenterBeam.transform;
            _lowestY = _ball.position.y;
            transform.position = GetCameraPosition();
            transform.LookAt(GetLookTarget());
        }

        private void LateUpdate()
        {
            if (_ball == null || _beam == null)
                return;

            _lowestY = Mathf.Min(_lowestY, _ball.position.y);
            Vector3 ideal = GetCameraPosition();
            transform.position = Vector3.SmoothDamp(transform.position, ideal, ref _velocity, _followSmoothTime);
            transform.LookAt(GetLookTarget());
        }

        private Vector3 GetCameraPosition()
        {
            Vector3 target = GetLookTarget();
            Vector3 toBeam = Vector3.ProjectOnPlane(_beam.position - target, Vector3.up).normalized;
            if (toBeam.sqrMagnitude < 0.001f)
                toBeam = Vector3.forward;
            return target - (toBeam + _directionOffset) * _distance;
        }

        private Vector3 GetLookTarget()
        {
            Vector3 target = _ball.position;
            target.y = _lowestY;
            return target;
        }
    }
}
