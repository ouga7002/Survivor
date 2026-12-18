using UnityEngine;

public class CrabHPBar : MonoBehaviour
{
    [SerializeField] private CrabController crab;
    [SerializeField] private SpriteRenderer fillRenderer;

    private Vector3 originalScale;

    private Vector2 originalSize;
    private Vector3 originalPosition;

    void Start()
    {
        if (crab == null)
        {
            crab = GetComponentInParent<CrabController>();
        }

        if (fillRenderer != null)
        {
            originalSize = fillRenderer.size;
            originalPosition = fillRenderer.transform.localPosition;
        }
    }


    void Update()
    {
        if (crab == null || fillRenderer == null) return;

        float hpRate = crab.CurrentHP / crab.MaxHP;

        Vector2 currentSize = fillRenderer.size;
        currentSize.x = originalSize.x * hpRate;

        fillRenderer.size = currentSize;

        // FillのScaleを考慮して左端を固定
        float scaleX = fillRenderer.transform.localScale.x;

        fillRenderer.transform.localPosition = new Vector3(
            originalPosition.x -
            (originalSize.x - currentSize.x) * scaleX / 2f,
            originalPosition.y,
            originalPosition.z
        );
    }

}
