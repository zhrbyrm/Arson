using UnityEngine;
using TMPro;

public class SimpleChatAssistant : MonoBehaviour
{
    public TMP_InputField userInput;
    public TMP_Text botText;

    void Start()
    {
        botText.text = "Merhaba! Size nasýl yardýmcý olabilirim?";
    }

    public void OnSend()
    {
        string msg = userInput.text.ToLower();

        if (msg.Contains("merhaba"))
            botText.text = "Merhaba! AR uygulamasýna hoþ geldiniz.";
        else if (msg.Contains("yardým"))
            botText.text = "Kamerayý görsele tutarak artýrýlmýþ gerçekliði baþlatabilirsiniz.";
        else if (msg.Contains("nasýl"))
            botText.text = "Ekrandaki yönlendirmeleri takip edebilirsiniz.";
        else
            botText.text = "Bu konuda yardýmcý olamadým.";

        userInput.text = "";
    }
}
