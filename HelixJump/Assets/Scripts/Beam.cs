using UnityEngine;

namespace HelixJump.Gameplay
{
    [DisallowMultipleComponent]
    public sealed class Beam : MonoBehaviour
    {
        public void SetHalfHeight(float halfHeight)
        {
            Vector3 scale = transform.localScale;
            scale.y = halfHeight;
            transform.localScale = scale;
        }
    }
}
