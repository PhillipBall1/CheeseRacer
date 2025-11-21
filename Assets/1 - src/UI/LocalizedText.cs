using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LocalizedText : MonoBehaviour
{
    public string GetMessage(string text, int language)
    {
        string message = "";
        switch (language)
        {
            case 0: message = TextToEnglish(text); break;
            case 1: message = TextToSpanish(text); break;

        }

        return message;
    }

    private string TextToEnglish(string text)
    {

        return null;
    }

    private string TextToSpanish(string text)
    {
        return "";
    }


}
