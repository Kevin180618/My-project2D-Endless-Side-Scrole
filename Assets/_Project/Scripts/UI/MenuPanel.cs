using UnityEngine;

public class MenuPanel : MonoBehaviour
{
    [HideInInspector] public MainMenu mainMenu;

    public void Back()
    {
        mainMenu.BackToMain();
    }

    public void PlayClickSound()
    {
        GameAudio.Instance.PlayClick();
    }
}
