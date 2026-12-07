using UnityEngine;
using UnityEngine.SceneManagement;

namespace HelixJump.Gameplay
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(TowerBuilder), typeof(TowerRotation), typeof(RunHud))]
    public sealed class TowerRun : MonoBehaviour
    {
        private const float ClearanceUnderFloor = 0.45f;
        private const float LossDistanceUnderFinish = 3f;

        private TowerBuilder _tower;
        private TowerRotation _rotation;
        private RunHud _hud;
        private Ball _ball;
        private RunProgress _progress;
        private bool _reloading;

        private void Start()
        {
            _tower = GetComponent<TowerBuilder>();
            _rotation = GetComponent<TowerRotation>();
            _hud = GetComponent<RunHud>();
            _ball = _tower.PlayerBall;
            if (_ball == null || _tower.Finish == null)
            {
                _rotation.enabled = false;
                enabled = false;
                return;
            }

            float[] floorHeights = new float[_tower.Floors.Count];
            for (int i = 0; i < floorHeights.Length; i++)
                floorHeights[i] = _tower.Floors[i].transform.position.y - ClearanceUnderFloor;

            _progress = new RunProgress(floorHeights, _tower.Finish.transform.position.y - LossDistanceUnderFinish);
            _ball.ReachedFinish += HandleFinish;
            _hud.RetryRequested += RestartScene;
            RefreshHud();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                RestartScene();
                return;
            }

            if (_progress == null || _progress.Status != RunStatus.Playing)
                return;

            int previousCount = _progress.FloorsPassed;
            CheckHeight();
            if (_progress.Status == RunStatus.Lost)
                EndRun();
            else if (_progress.FloorsPassed != previousCount)
                RefreshHud();
        }

        private void OnDestroy()
        {
            if (_ball != null)
                _ball.ReachedFinish -= HandleFinish;
            if (_hud != null)
                _hud.RetryRequested -= RestartScene;
        }

        private void CheckHeight()
        {
            int previousCount = _progress.FloorsPassed;
            _progress.ObserveHeight(_ball.transform.position.y);
            for (int i = previousCount; i < _progress.FloorsPassed; i++)
            {
                Platform floor = _tower.Floors[i];
                if (floor != null)
                    floor.Break();
            }
        }

        private void HandleFinish()
        {
            CheckHeight();
            if (_progress.TryWin() || _progress.Status == RunStatus.Lost)
                EndRun();
        }

        private void EndRun()
        {
            _rotation.enabled = false;
            _ball.StopMotion();
            RefreshHud();
        }

        private void RefreshHud()
        {
            _hud.Show(_progress.Status, _progress.FloorsPassed, _progress.FloorCount);
        }

        private void RestartScene()
        {
            if (_reloading)
                return;

            int sceneIndex = gameObject.scene.buildIndex;
            if (sceneIndex < 0)
            {
                Debug.LogError("Add this scene to Build Settings before restarting.", this);
                return;
            }

            _reloading = true;
            SceneManager.LoadScene(sceneIndex);
        }
    }
}
