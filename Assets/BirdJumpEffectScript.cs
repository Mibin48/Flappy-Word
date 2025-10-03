using UnityEngine;

public class BirdJumpEffect : MonoBehaviour
{
    public float pulseDuration = 0.1f;
    public float scaleAmount = 1.2f;

    private Vector3 originalScale;
    private bool isPulsing = false;

    void Start()
    {
        originalScale = transform.localScale;
    }

    public void TriggerPulse()
    {
        if (!isPulsing)
        {
            StartCoroutine(Pulse());
        }
    }

    private System.Collections.IEnumerator Pulse()
    {
        isPulsing = true;
        transform.localScale = originalScale * scaleAmount;

        yield return new WaitForSeconds(pulseDuration);

        transform.localScale = originalScale;
        isPulsing = false;
    }
}
