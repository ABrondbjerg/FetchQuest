using System.Collections;
using TMPro;
using UnityEngine;

public class PickupMessageUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TextMeshProUGUI messageText;

    [Header("Timing")]
    [SerializeField] private float fadeInTime = 0.25f;
    [SerializeField] private float holdTime = 1.5f;
    [SerializeField] private float fadeOutTime = 0.35f;

    [Header("Scale Pop")]
    [SerializeField] private float startScale = 0.85f;
    [SerializeField] private float endScale = 1.05f;

    private Coroutine routine;

    private void Awake()
    {
        if (messageText == null)
            messageText = GetComponentInChildren<TextMeshProUGUI>(true);

        messageText.text = "";
        messageText.alpha = 0f;
        messageText.transform.localScale = Vector3.one;
        messageText.gameObject.SetActive(false);
    }

    public void ShowMessage(string message)
    {
        if (routine != null)
            StopCoroutine(routine);

        routine = StartCoroutine(ShowRoutine(message));
    }

    private IEnumerator ShowRoutine(string message)
    {
        messageText.gameObject.SetActive(true);
        messageText.text = message;

        // Reset
        messageText.alpha = 0f;
        messageText.transform.localScale = Vector3.one * startScale;

        // Fade + scale in
        float t = 0f;
        while (t < fadeInTime)
        {
            t += Time.deltaTime;
            float n = t / fadeInTime;

            messageText.alpha = Mathf.Lerp(0f, 1f, n);
            messageText.transform.localScale = Vector3.Lerp(
                Vector3.one * startScale,
                Vector3.one * endScale,
                n
            );

            yield return null;
        }

        messageText.alpha = 1f;
        messageText.transform.localScale = Vector3.one;

        // Hold
        yield return new WaitForSeconds(holdTime);

        // Fade out
        t = 0f;
        while (t < fadeOutTime)
        {
            t += Time.deltaTime;
            float n = t / fadeOutTime;
            messageText.alpha = Mathf.Lerp(1f, 0f, n);
            yield return null;
        }

        messageText.alpha = 0f;
        messageText.text = "";
        messageText.gameObject.SetActive(false);
        routine = null;
    }
}
