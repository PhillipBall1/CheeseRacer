using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using static PlayerData;
using System;

public class TranslateTextObject : MonoBehaviour
{
    private TMP_Text textComponent;
    private string originalText;
    private GoogleTranslateManager translator;

    private void Awake()
    {
        textComponent = GetComponent<TMP_Text>();
        originalText = textComponent.text;
        translator = FindObjectOfType<GoogleTranslateManager>();

        if (Enum.TryParse(PlayerPrefs.GetString("Language"), out SupportedLanguages newLanguage))
        {
            TranslateText(newLanguage);
        }
        else
        {
            TranslateText(SupportedLanguages.English);
        }
    }

    public void TranslateText(PlayerData.SupportedLanguages newLanguage)
    {
        if (translator == null) return;

        string targetLanguage = GetLanguageCode(newLanguage);
        StartCoroutine(translator.TranslateText(originalText, targetLanguage, translatedText =>
        {
            textComponent.text = translatedText;
        }));
    }

    private string GetLanguageCode(SupportedLanguages language)
    {
        switch (language)
        {
            case SupportedLanguages.English: return "en";
            case SupportedLanguages.Hindi: return "hi";
            case SupportedLanguages.Spanish: return "es";
            case SupportedLanguages.French: return "fr";
            case SupportedLanguages.Portuguese: return "pt";
            case SupportedLanguages.Russian: return "ru";
            case SupportedLanguages.Indonesian: return "id";
            case SupportedLanguages.German: return "de";
            case SupportedLanguages.Italian: return "it";
            default: return "en";
        }
    }
}
