using UnityEngine;

public class PlatformShrinker : MonoBehaviour
{
    public float shrinkDuration = 20f;
    public float minScale = 0.2f;
    public float startRadius = 5f;
    public float endRadius = 1f;

    private Vector3 originalScale;
    private float timer = 0f;
    private bool shrinking = false;

    public float TotalDuration => shrinkDuration;
    public float RemainingTime => Mathf.Max(0, shrinkDuration - timer);
    public bool IsShrinking => shrinking;

    void Awake()
    {
        originalScale = transform.localScale;
    }

    public void ResetAndStop()
    {
        transform.localScale = originalScale;
        shrinking = false;
        timer = 0f;
    }

    public void BeginShrink()
    {
        shrinking = true;
        timer = 0f;
    }

    void Update()
    {
        if (!shrinking) return;

        timer += Time.deltaTime;
        float t = timer / shrinkDuration;
        float scale = Mathf.Lerp(1f, minScale, t);
        transform.localScale = originalScale * scale;

        // ❌ Eliminado: GameManager.Instance?.OnPlatformGone();
        if (t >= 1f)
        {
            shrinking = false;
            // No se notifica nada al GameManager porque ya no hay empates.
        }
    }
}
