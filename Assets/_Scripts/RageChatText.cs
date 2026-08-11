using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class RageChatText : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI chatText;

    public void SetText(string name, string text, Color color)
    {
        chatText.text = $"<color=#{color.ToHexString()}>{name}:</color> {text}";
    }
}
