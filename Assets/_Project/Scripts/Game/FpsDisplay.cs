using UnityEngine;
using UnityEngine.UI;

public class FpsDisplay : MonoBehaviour
{
    public Text fpsText;
    public float updateInterval = 0.5f;

    private int frameCount;
    private float timer;

    void Update()
    {
        frameCount++;
        timer += Time.unscaledDeltaTime;

        if (timer < updateInterval)
            return;

        int fps = Mathf.RoundToInt(frameCount / timer);
        fpsText.text = "FPS: " + fps;

        frameCount = 0;
        timer = 0f;
    }
}