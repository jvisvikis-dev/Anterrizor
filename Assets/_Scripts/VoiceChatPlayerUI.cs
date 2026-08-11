using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class VoiceChatPlayerUI : MonoBehaviour
{
    [SerializeField] private Image background;
    [SerializeField] private TextMeshProUGUI nameText;

    public void SetNameText(string text)
    {
        nameText.text = text;
    }

    public void SetBackgroundColour(Color color)
    {
        background.color = color;
    }
}
