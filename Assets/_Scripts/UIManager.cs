using UnityEngine;

public class UIManager : MonoBehaviour
{
    private static UIManager instance;
    public static UIManager Instance => instance;
    [SerializeField] private VoiceChatPlayerUI voiceChatPlayerUIPrefab;
    [SerializeField] private GameObject voiceChatArea;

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

    public void InstantiateVoiceChatUI(string name, float time)
    {
        VoiceChatPlayerUI voiceChatUI = Instantiate(voiceChatPlayerUIPrefab, voiceChatArea.transform);
        voiceChatUI.SetNameText(name);
        Destroy(voiceChatUI.gameObject, time);
    }
}
