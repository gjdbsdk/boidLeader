using TMPro;
using UnityEngine;

public class SubtitleController : MonoBehaviour
{
    public TextMeshProUGUI subtitleText;

    void Awake()
    {
        ClearSubtitle();
    }

    public void ClearSubtitle()
    {
        if (subtitleText != null)
            subtitleText.text = "";
    }

    public void ShowLine1()
    {
        SetText("Kid: Mom, Mom! Guess what I learned at school today!");
    }

    public void ShowLine2()
    {
        SetText("Mom: Hmm... robotics again? Or water purification?");
    }

    public void ShowLine3()
    {
        SetText("Kid: No! Fish! Did you know there used to be real, living fish? They swam so smoothly, without stuttering like that!");
    }

    public void ShowLine4()
    {
        SetText("Mom: Yeah, I saw them in a book when I was little. People like us just have to settle for watching these now.");
    }

    public void ShowLine5()
    {
        SetText("Kid: Whoa... what does a real fish feel like? I wish I could see one just once...");
    }

    public void ShowLine6()
    {
        SetText("Kid: Hey, hey! Look over there! Is that a fish?");
    }

    public void ShowLine7()
    {
        SetText("Mom: Oh... it really is. I heard a rumor some rich collector still kept real fish... guess it was that house.");
    }

    public void ShowLine8()
    {
        SetText("Kid: Whoa... is that... a real... fish...?");
    }

    private void SetText(string message)
    {
        if (subtitleText != null)
            subtitleText.text = message;
    }
}