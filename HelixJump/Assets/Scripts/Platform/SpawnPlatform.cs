using UnityEngine;

namespace HelixJump.Gameplay
{
    public sealed class SpawnPlatform : Platform
    {
        [SerializeField] private Ball _ball;
        [SerializeField] private Transform _spawnPoint;

        public bool IsConfigured => _ball != null && _spawnPoint != null;

        public Ball SpawnBall()
        {
            return Instantiate(_ball, _spawnPoint.position, Quaternion.identity);
        }
    }
}
