using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;

public class Storyboard : MonoBehaviour
{
    [SerializeField] private GameObject storyboardUI;
    [SerializeField] private List<GameObject> imagesInStoryboard;
    [SerializeField] private AudioClip storyboardMusic;
    [SerializeField] private GameObject continueButton;

    private void Start()
    {
        storyboardUI.SetActive(true);
        if (storyboardMusic != null) AudioManager.Instance.PlayMusic(storyboardMusic);
        
        foreach (var image in imagesInStoryboard)
        {
            var canvasGroup = image.GetComponent<CanvasGroup>();
            if (canvasGroup != null) canvasGroup.alpha = 0f;
            image.SetActive(false);
        }

        StartCoroutine(PlayImagesSequentially());
    }

    public void CloseStoryboard()
    {
        storyboardUI.SetActive(false);
        AudioManager.Instance.StopMusic();
    }

    private IEnumerator PlayImagesSequentially()
    {
        foreach (var image in imagesInStoryboard)
        {
            image.SetActive(true);
            var canvasGroup = image.GetComponent<CanvasGroup>();
            if (canvasGroup != null)
            {
                Tween fadeIn = canvasGroup.DOFade(1f, 1f);
                yield return fadeIn.WaitForCompletion();
            }
            yield return new WaitForSecondsRealtime(2f);
        }

        Tween buttonFadeIn = continueButton.GetComponent<CanvasGroup>().DOFade(1f, 1f);
        yield return buttonFadeIn.WaitForCompletion();
    }
}
