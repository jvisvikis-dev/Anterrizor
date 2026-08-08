using TMPro;
using UnityEngine;

public class VoiceChatPlayerUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI nameText;

    public void SetNameText(string text)
    {
        nameText.text = text;
    }
}
