using UnityEngine;
using UnityEngine.UI;

public class MusicToggleUI : MonoBehaviour
{
    [Header("UI References")]
    public Toggle toggle;
    public Image icon;
    public Sprite soundOnIcon;
    public Sprite soundOffIcon;

    void Start()
    {
        if (toggle == null)
            toggle = GetComponent<Toggle>();

        // Initialize toggle based on current mute state
        bool isCurrentlyMuted = MusicManager.Instance.IsMuted();
        toggle.isOn = !isCurrentlyMuted; // ON means sound is playing

        // Listen for toggle changes
        toggle.onValueChanged.AddListener(OnToggleChanged);

        UpdateIcon();
    }

    void OnToggleChanged(bool isOn)
    {
        // Only toggle when the user changes state (avoid double flip)
        bool isMuted = MusicManager.Instance.IsMuted();

        // If the new toggle state doesn’t match current mute state, change it
        if (isMuted == isOn)
        {
            MusicManager.Instance.ToggleMute();
        }

        UpdateIcon();
    }

    void UpdateIcon()
    {
        if (icon == null) return;

        if (MusicManager.Instance.IsMuted())
            icon.sprite = soundOffIcon;
        else
            icon.sprite = soundOnIcon;
    }
}
