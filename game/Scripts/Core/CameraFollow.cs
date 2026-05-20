using UnityEngine;

namespace DaotuGame.Core
{
    /// <summary>
    /// 摄像机跟随 - 平滑跟随目标物体
    /// </summary>
    public class CameraFollow : MonoBehaviour
    {
        [Header("跟随目标")]
        public Transform target;

        [Header("跟随设置")]
        public float smoothSpeed = 5f;
        public Vector3 offset = new Vector3(0, 0, -10f);

        [Header("边界限制")]
        public bool useBounds = false;
        public Vector2 minBounds;
        public Vector2 maxBounds;

        private void LateUpdate()
        {
            if (target == null) return;

            Vector3 desiredPosition = target.position + offset;
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

            if (useBounds)
            {
                smoothedPosition.x = Mathf.Clamp(smoothedPosition.x, minBounds.x, maxBounds.x);
                smoothedPosition.y = Mathf.Clamp(smoothedPosition.y, minBounds.y, maxBounds.y);
            }

            transform.position = smoothedPosition;
        }
    }
}
