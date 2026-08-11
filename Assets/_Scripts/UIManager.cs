using UnityEngine;

public class UIManager : MonoBehaviour
{
    private static UIManager instance;
    public static UIManager Instance => instance;
    [SerializeField] private Color redTeam;
    [SerializeField] private Color blueTeam;
    [SerializeField] private VoiceChatPlayerUI voiceChatPlayerUIPrefab;
    [SerializeField] private RageChatText rageChatTextPrefab;
    [SerializeField] private GameObject voiceChatArea;
    [SerializeField] private GameObject textChatContent;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void InstantiateVoiceChatUI(string name, float time, bool isRed)
    {
        VoiceChatPlayerUI voiceChatUI = Instantiate(voiceChatPlayerUIPrefab, voiceChatArea.transform);
        voiceChatUI.SetNameText(name);
        Destroy(voiceChatUI.gameObject, time);
    }

    public void InstantiateTextChatUI(string name, string text, bool isRed)
    {
        RageChatText rageTextUI = Instantiate(rageChatTextPrefab, textChatContent.transform);
        Color color = isRed ? redTeam : blueTeam;
        rageTextUI.SetText(name, text, color);
    }
}
