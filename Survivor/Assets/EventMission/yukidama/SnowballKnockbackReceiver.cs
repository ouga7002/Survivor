using UnityEngine;

public class SnowballKnockbackReceiver : MonoBehaviour
{
    [SerializeField] private bool destroyEnemyWhenOffScreen = false;
    [SerializeField] private float maxKnockbackTime = 2.0f;

    private Vector2 knockbackDir;
    private float speed;
    private float margin;
    private Camera targetCamera;
    private float timer;
    private bool isLaunched;

    public void Launch(Vector2 direction, float knockbackSpeed, float offScreenMargin, Camera cam)
    {
        knockbackDir = direction.normalized;
        speed = knockbackSpeed;
        margin = offScreenMargin;
        targetCamera = cam != null ? cam : Camera.main;
        timer = 0f;
        isLaunched = true;
    }

    private void LateUpdate()
    {
        if (!isLaunched)
            return;

        float dt = Time.deltaTime;
        timer += dt;

        // 敵自身の移動AIに負けないよう LateUpdate で画面外へ押し出す
        transform.position += (Vector3)(knockbackDir * speed * dt);

        if (IsOutsideCamera() || timer >= maxKnockbackTime)
        {
            isLaunched = false;

            if (destroyEnemyWhenOffScreen)
            {
                Destroy(gameObject);
            }
            else
            {
                Destroy(this);
            }
        }
    }

    private bool IsOutsideCamera()
    {
        if (targetCamera == null)
            return true;

        Vector3 viewPos = targetCamera.WorldToViewportPoint(transform.position);
        return viewPos.x < -margin || viewPos.x > 1f + margin ||
               viewPos.y < -margin || viewPos.y > 1f + margin;
    }
}
