using System;
using UnityEngine;

namespace HelixJump.Gameplay
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Rigidbody))]
    public sealed class Ball : MonoBehaviour
    {
        private Rigidbody _body;
        private bool _finished;

        public event Action ReachedFinish;

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
            _body.interpolation = RigidbodyInterpolation.Interpolate;
            _body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        }

        public void NotifyFinish()
        {
            if (_finished)
                return;

            _finished = true;
            ReachedFinish?.Invoke();
        }

        public void StopMotion()
        {
            _body.velocity = Vector3.zero;
            _body.angularVelocity = Vector3.zero;
            _body.collisionDetectionMode = CollisionDetectionMode.Discrete;
            _body.isKinematic = true;
        }
    }
}
