using UnityEngine;
using UnityEngine.UI;
using System.Collections;
 
public class ScreenFader : MonoBehaviour
{
    [SerializeField]private Image _fadeImage;
    [SerializeField]private float _fadeDuration = 7.0f;
 
    public void StartFade()
    {
        StartCoroutine(FadeOut());
        _fadeImage.gameObject.SetActive(true);
    }
 
    private IEnumerator FadeOut()
    {
        float timer = 0f;
        Color startColor = _fadeImage.color;
        Color endColor = new Color(0f, 0f, 0f, 1f);
 
        while (timer < _fadeDuration)
        {
            _fadeImage.color = Color.Lerp(startColor, endColor, timer / _fadeDuration);
            timer += Time.deltaTime;
            yield return null;
        }
        
        _fadeImage.color = endColor;
    }
}