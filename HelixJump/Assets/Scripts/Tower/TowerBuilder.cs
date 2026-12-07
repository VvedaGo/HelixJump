using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace HelixJump.Gameplay
{
    [DisallowMultipleComponent]
    public sealed class TowerBuilder : MonoBehaviour
    {
        private const float FullTurn = 360f;
        private const float BeamEndPadding = 0.5f;

        [SerializeField, Min(0)] private int _levelCount = 8;
        [SerializeField, Min(0.5f)] private float _platformSpacing = 2f;
        [SerializeField] private GameObject _beam;
        [FormerlySerializedAs("_spawnPlanform")]
        [SerializeField] private SpawnPlatform _spawnPlatform;
        [FormerlySerializedAs("_planform")]
        [SerializeField] private Platform[] _platforms;
        [FormerlySerializedAs("_finishPlanform")]
        [SerializeField] private FinishPlatform _finishPlatform;

        private readonly List<Platform> _floors = new List<Platform>();

        public IReadOnlyList<Platform> Floors => _floors;
        public Beam CenterBeam { get; private set; }
        public Ball PlayerBall { get; private set; }
        public FinishPlatform Finish { get; private set; }

        private void Awake()
        {
            List<Platform> variants = GetFloorVariants();
            if (_beam == null || !_beam.TryGetComponent(out Beam beam) ||
                _spawnPlatform == null || !_spawnPlatform.IsConfigured || _finishPlatform == null ||
                (_levelCount > 0 && variants.Count == 0))
            {
                Debug.LogError("TowerBuilder needs a beam, configured spawn, finish and at least one playable floor.", this);
                enabled = false;
                return;
            }

            CenterBeam = Instantiate(beam, transform);
            float halfHeight = (_levelCount + 1) * _platformSpacing * 0.5f + BeamEndPadding;
            CenterBeam.SetHalfHeight(halfHeight);

            Vector3 position = CenterBeam.transform.position + Vector3.up * halfHeight;
            SpawnPlatform start = Instantiate(_spawnPlatform, position, RandomYaw(), transform);

            for (int i = 0; i < _levelCount; i++)
            {
                position -= Vector3.up * _platformSpacing;
                Platform variant = variants[Random.Range(0, variants.Count)];
                _floors.Add(Instantiate(variant, position, RandomYaw(), transform));
            }

            position -= Vector3.up * _platformSpacing;
            Finish = Instantiate(_finishPlatform, position, RandomYaw(), transform);
            PlayerBall = start.SpawnBall();
        }

        private List<Platform> GetFloorVariants()
        {
            var variants = new List<Platform>();
            if (_platforms == null)
                return variants;

            foreach (Platform platform in _platforms)
            {
                if (platform != null && !(platform is SpawnPlatform) && !(platform is FinishPlatform))
                    variants.Add(platform);
            }

            return variants;
        }

        private Quaternion RandomYaw()
        {
            return Quaternion.Euler(0f, Random.Range(0f, FullTurn), 0f);
        }
    }
}
