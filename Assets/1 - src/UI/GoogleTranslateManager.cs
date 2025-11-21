using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class GoogleTranslateManager : MonoBehaviour
{
    private string API_KEY = Keys.GOOGLEAPI_KEY;
    private string TRANSLATE_URL = Keys.TRANSLATE_API_KEY;

    [System.Serializable]
    private class TranslationData
    {
        public Translation[] translations;
    }

    [System.Serializable]
    private class Translation
    {
        public string translatedText;
    }

    [System.Serializable]
    private class ResponseData
    {
        public TranslationData data;
    }

    public IEnumerator TranslateText(string text, string targetLanguage, System.Action<string> callback)
    {
        string url = $"{TRANSLATE_URL}?q={UnityWebRequest.EscapeURL(text)}&target={targetLanguage}&format=text&key={API_KEY}";
        Debug.Log("Entering Translation");
        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                ResponseData jsonResponse = JsonUtility.FromJson<ResponseData>(request.downloadHandler.text);
                if (jsonResponse?.data?.translations != null && jsonResponse.data.translations.Length > 0)
                {
                    callback?.Invoke(jsonResponse.data.translations[0].translatedText);
                    yield break;
                }
            }

            Debug.LogError($"Translation failed: {request.error}");
            callback?.Invoke(text); 
        }
    }
}
