using UnityEngine;
using TMPro;
using System.Collections;

public class NotePopupUI : MonoBehaviour
{
    public PlayerMovement playerMovement;
    [Header("UI")]
    public CanvasGroup canvasGroup;
    public TMP_Text titleText;
    public TMP_Text contentText;

    [Header("Settings")]
    public float fadeDuration = 0.3f;

    private bool isOpen = false;
    private Coroutine fadeCoroutine;

    public bool IsOpen => isOpen;

    void Start()
    {
        canvasGroup.alpha = 0;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        gameObject.SetActive(false);
    }

    void Update()
    {
        if (isOpen &&
            (Input.GetKeyDown(KeyCode.Escape) ||
             Input.GetKeyDown(KeyCode.E)))
        {
            Close();
        }
    }

    public void Open(string title, string content)
    {
        gameObject.SetActive(true);

        titleText.text = title;
        contentText.text = content;

        isOpen = true;

        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
        playerMovement.enabled = false;
        StartFade(1f);
    }

    public void Close()
    {
        if (!isOpen) return;

        isOpen = false;

        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        StartFade(0f);
    }

    void StartFade(float targetAlpha)
    {
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
        }

        fadeCoroutine = StartCoroutine(
            FadeEffect(targetAlpha)
        );
    }

    IEnumerator FadeEffect(float targetAlpha)
    {
        float startAlpha = canvasGroup.alpha;
        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;

            float progress = Mathf.Clamp01(
                timer / fadeDuration
            );

            canvasGroup.alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                progress
            );

            yield return null;
        }

        canvasGroup.alpha = targetAlpha;

        if (targetAlpha == 0f)
        {
            gameObject.SetActive(false);

            if (playerMovement != null)
            {
                playerMovement.enabled = true;
            }
        }

        fadeCoroutine = null;
    }
}