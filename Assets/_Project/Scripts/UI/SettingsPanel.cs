using Solo.MOST_IN_ONE;
using UnityEngine;
using UnityEngine.UI;

public class SettingsPanel : MenuPanel
{
    public Image soundButtonImage;
    public Text soundButtonText;
    public Image hapticsButtonImage;
    public Text hapticsButtonText;
    public Color onColor = new Color(0.3f, 0.75f, 0.35f);
    public Color offColor = new Color(0.55f, 0.58f, 0.66f);

    void OnEnable()
    {
        UpdateButtons();
    }

    public void ToggleSound()
    {
        GameSettings.SoundOn = !GameSettings.SoundOn;
        UpdateButtons();
    }

    public void ToggleHaptics()
    {
        GameSettings.HapticsOn = !GameSettings.HapticsOn;
        UpdateButtons();

        if (GameSettings.HapticsOn)
            MOST_HapticFeedback.Generate(MOST_HapticFeedback.HapticTypes.MediumImpact);
    }

    void UpdateButtons()
    {
        UpdateToggle(soundButtonImage, soundButtonText, GameSettings.SoundOn);
        UpdateToggle(hapticsButtonImage, hapticsButtonText, GameSettings.HapticsOn);
    }

    void UpdateToggle(Image buttonImage, Text buttonText, bool isOn)
    {
        buttonImage.color = isOn ? onColor : offColor;
        buttonText.text = isOn ? "ON" : "OFF";
    }
}
