using UnityEngine;
using System;
using DG.Tweening;
using DG.Tweening.Core;
using TMPro;

public class UIManager : SingletonMonoBehaviour<UIManager>
{
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject hud;
    [SerializeField] private GameObject interactPrompt;
    [SerializeField] private GameObject upgradePrompt;

    protected override void Awake()
    {
        base.Awake();
    }

    private void OnEnable()
    {
        GameEvents.OnPauseStateChanged += HandlePauseStateChanged;
        GameEvents.OnEnterCheeseArea += ShowInteractPrompt;
        GameEvents.OnCheeseInteracted += HideInteractPrompt;
        GameEvents.OnCheeseInteracted += ShowUpgradePrompt;
        GameEvents.OnExitCheeseArea += HideInteractPrompt;
    }

    private void OnDisable()
    {
        GameEvents.OnPauseStateChanged -= HandlePauseStateChanged;
        GameEvents.OnEnterCheeseArea -= ShowInteractPrompt;
        GameEvents.OnCheeseInteracted -= HideInteractPrompt;
        GameEvents.OnCheeseInteracted -= ShowUpgradePrompt;
        GameEvents.OnExitCheeseArea -= HideInteractPrompt;
    }

    private void Start()
    {
        bool isPaused = GameManager.Instance != null && GameManager.Instance.IsPaused;
        SyncUI(isPaused);
        HideInteractPrompt(this, EventArgs.Empty);
    }

    private void HandlePauseStateChanged(object sender, bool isPaused)
    {
        SyncUI(isPaused);
    }

    private void SyncUI(bool isPaused)
    {
        if (pauseMenu != null)
        {
            pauseMenu.SetActive(isPaused);
        }

        if (hud != null)
        {
            hud.SetActive(!isPaused);
        }
    }

    private void ShowInteractPrompt(object sender, EventArgs e)
    {
        if (interactPrompt != null)
        {
            interactPrompt.SetActive(true);
        }
    }

    private void HideInteractPrompt(object sender, EventArgs e)
    {
        if (interactPrompt != null)
        {
            interactPrompt.SetActive(false);
        }
    }

    private void ShowUpgradePrompt(object sender, EventArgs e)
    {
        if (upgradePrompt != null)
        {   
            RectTransform rectTransform = upgradePrompt.GetComponent<RectTransform>();
            TMP_Text text = upgradePrompt.GetComponent<TMP_Text>();
            Tween moveUp = rectTransform.DOAnchorPos(
                new Vector2(rectTransform.anchoredPosition.x, rectTransform.anchoredPosition.y + 100f), 1.5f)
                .SetEase(Ease.OutBack);
            Tween fadeOut = text.DOFade(0f, 1.5f).SetEase(Ease.InQuad);
            DOTween.Sequence()
                .AppendCallback(() => upgradePrompt.SetActive(true))
                .Append(moveUp)
                .Join(fadeOut)
                .AppendInterval(2f)
                .AppendCallback(() => upgradePrompt.SetActive(false))
                .OnComplete(() =>
                {
                    // Reset position and alpha for next time
                    rectTransform.anchoredPosition = new Vector2(rectTransform.anchoredPosition.x, rectTransform.anchoredPosition.y - 100f);
                    text.alpha = 1f;
                });
        }
    }
}
