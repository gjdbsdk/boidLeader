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
        SetText("Kid: No! Fish! Did you know there used to be real, living fish?\n They swam so smoothly, without stuttering like that!");
    }

    public void ShowLine4()
    {
        SetText("Mom: Yeah, I saw them in a book when I was little.\n People like us just have to settle for watching these now.");
    }

    public void ShowLine5()
    {
        SetText("Kid: Whoa... what does a real fish feel like?\n I wish I could see one just once...");
    }

    public void ShowLine6()
    {
        SetText("Kid: Hey, hey! Look over there! Is that a fish?");
    }

    public void ShowLine7()
    {
        SetText("Mom: Oh... it really is. \nI heard a rumor some rich collector still kept real fish... guess it was that house.");
    }

    public void ShowLine8()
    {
        SetText("Kid: Whoa... is that... a real... fish...?");
    }
    
    public void ShowSearchLine1()
    {
        SetText("Kid: Hmm... where could that rich collector's house be...?");
    }

    public void ShowSearchLine2()
    {
        SetText("Kid: Yay! Found it!");
    }

    
    public void ShowSearchLine3()
    {
        SetText("Kid: Hmm...");
    }

    public void AquariumLine1()
    {
        SetText("Kid: Whoa... they're real... real fish!");
    }

    public void AquariumLine2()
    {
        SetText("They're actually swimming... not robots.");
    }

    public void AquariumLine3()
    {
        SetText("Guard: Hey! Stop right there! You're not allowed in here!");
    }
    public void AquariumLine4()
    {
        SetText("Guard: Intruder! Grab the kid!");
    }
    public void AquariumLine5()
    {
        SetText("Kid: Uh-oh...!");
    }
    public void AquariumLine6()
    {
        SetText("Kid: No... I can't just leave them here.");
    }
    public void AquariumLine7()
    {
        SetText("Kid: That button... I think it might open the tank.");
    }

    public void AquariumLine8()
    {
        SetText("Kid: What do I do...?");
    }

    private void SetText(string message)
    {
        if (subtitleText != null)
            subtitleText.text = message;
    }
}