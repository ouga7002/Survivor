using UnityEngine;

public class SnowballProjectile : MonoBehaviour
{
    [Header("移動・持続設定")]
    [SerializeField] private float moveSpeed = 14.0f;
    [SerializeField] private float duration = 5.0f;

    [Header("吹き飛ばし設定")]
    [SerializeField] private float knockbackSpeed = 35.0f;
    [SerializeField] private float offScreenMargin = 0.15f;
    [SerializeField] private string enemyTag = "Enemy";

    [Header("着弾アニメーション設定")]
    [SerializeField] private Animator animator;
    [SerializeField] private Collider2D hitCollider;
    [SerializeField] private string hitStateName = "Snowball_Hit";
    [SerializeField] private float fallbackDestroyDelay = 0.25f;
    [SerializeField] private bool stopMoveOnHit = true;

    private Vector2 moveDirection;
    private float lifeTimer;
    private bool hasHit;
    private Camera mainCamera;

    private void Start()
    {
        mainCamera = Camera.main;

        // 飛翔中はアニメを動かさない（静止スプライトのまま移動）
        if (animator != null)
        {
            animator.enabled = false;
        }

        if (moveDirection.sqrMagnitude < 0.001f)
        {
            PickRandomDirection();
        }
    }

    public void SetDirection(Vector2 direction)
    {
        if (direction.sqrMagnitude > 0.001f)
        {
            moveDirection = direction.normalized;
            UpdateRotation();
        }
    }

    private void Update()
    {
        if (hasHit && stopMoveOnHit)
            return;

        float dt = Time.deltaTime;
        lifeTimer += dt;

        if (!hasHit && lifeTimer >= duration)
        {
            Destroy(gameObject);
            return;
        }

        transform.Translate(moveDirection * moveSpeed * dt, Space.World);
    }

    private void PickRandomDirection()
    {
        float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        moveDirection = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)).normalized;
        UpdateRotation();
    }

    private void UpdateRotation()
    {
        float angleDeg = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angleDeg);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit)
            return;

        // Enemy 以外のトリガーではアニメも吹き飛ばしも発火しない
        if (!other.CompareTag(enemyTag))
            return;

        hasHit = true;

        if (hitCollider != null)
        {
            hitCollider.enabled = false;
        }

        KnockbackOffScreen(other.transform);
        PlayHitAnimationAndDestroy();
    }

    private void PlayHitAnimationAndDestroy()
    {
        if (animator == null)
        {
            Destroy(gameObject);
            return;
        }

        animator.enabled = true;
        animator.Play(hitStateName, 0, 0f);
        animator.Update(0f);

        float clipLength = GetCurrentClipLength(fallbackDestroyDelay);
        Destroy(gameObject, clipLength);
    }

    private float GetCurrentClipLength(float fallback)
    {
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        if (stateInfo.length > 0f)
        {
            return stateInfo.length;
        }
        return fallback;
    }

    private void KnockbackOffScreen(Transform enemyTransform)
    {
        Vector2 blowDirection = moveDirection;
        if (blowDirection.sqrMagnitude < 0.001f)
        {
            blowDirection = ((Vector2)enemyTransform.position - (Vector2)transform.position).normalized;
        }

        SnowballKnockbackReceiver receiver = enemyTransform.GetComponent<SnowballKnockbackReceiver>();
        if (receiver == null)
        {
            receiver = enemyTransform.gameObject.AddComponent<SnowballKnockbackReceiver>();
        }

        receiver.Launch(blowDirection, knockbackSpeed, offScreenMargin, mainCamera);
    }
}
