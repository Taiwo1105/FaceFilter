using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class UIManager_Bounce : MonoBehaviour
{
    [Header("Panels")]
    public RectTransform infoPanel;
    public RectTransform navigationPanel;

    [Header("Animation Settings")]
    public float bounceDuration = 0.4f;
    public float bounceScale = 1.2f;

    private RectTransform currentPanel;

    void Start()
    {
        // Start on Navigation Panel
        ShowPanel(navigationPanel);
        HidePanel(infoPanel);
    }

    public void ShowInfoPanel()
    {
        StartCoroutine(SwitchPanelWithBounce(navigationPanel, infoPanel));
    }

    public void ShowNavigationPanel()
    {
        StartCoroutine(SwitchPanelWithBounce(infoPanel, navigationPanel));
    }

    public void GoToARScene()
    {
        StartCoroutine(LoadSceneWithBounce("FaceFilter")); // your AR scene name
    }

    private IEnumerator SwitchPanelWithBounce(RectTransform from, RectTransform to)
    {
        // Hide old panel
        from.gameObject.SetActive(false);

        // Show new panel and animate bounce
        to.localScale = Vector3.zero;
        to.gameObject.SetActive(true);

        float t = 0f;
        while (t < bounceDuration)
        {
            t += Time.deltaTime;
            float normalized = t / bounceDuration;
            float scale = Mathf.Sin(normalized * Mathf.PI); // bounce effect
            to.localScale = Vector3.one * Mathf.Lerp(0.8f, bounceScale, scale);
            yield return null;
        }

        to.localScale = Vector3.one; // reset
        currentPanel = to;
    }

    private IEnumerator LoadSceneWithBounce(string sceneName)
    {
        // Bounce the current panel before loading
        RectTransform panel = currentPanel != null ? currentPanel : navigationPanel;

        float t = 0f;
        Vector3 startScale = panel.localScale;
        Vector3 targetScale = Vector3.one * bounceScale;

        // Bounce up
        while (t < bounceDuration / 2)
        {
            t += Time.deltaTime;
            panel.localScale = Vector3.Lerp(startScale, targetScale, t / (bounceDuration / 2));
            yield return null;
        }

        // Bounce down
        t = 0f;
        while (t < bounceDuration / 2)
        {
            t += Time.deltaTime;
            panel.localScale = Vector3.Lerp(targetScale, Vector3.one, t / (bounceDuration / 2));
            yield return null;
        }

        // Load AR scene
        SceneManager.LoadScene(sceneName);
    }

    private void HidePanel(RectTransform panel)
    {
        panel.gameObject.SetActive(false);
    }

    private void ShowPanel(RectTransform panel)
    {
        panel.gameObject.SetActive(true);
        panel.localScale = Vector3.one;
        currentPanel = panel;
    }
}

