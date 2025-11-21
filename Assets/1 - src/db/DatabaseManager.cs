using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Collections.Generic;
using System;

public class DatabaseManager : MonoBehaviour
{
    private string baseUrl = Keys.DATABASE_URL;
    private SteamProfile steam;

    private void Awake()
    {
        steam = FindObjectOfType<SteamProfile>();
    }

    #region GET

    public IEnumerator GetScores(string gameMode, string playerID, System.Action<ScoreData> callback)
    {
        UnityWebRequest request = UnityWebRequest.Get(baseUrl + "/" + gameMode + "/" + playerID);
        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            string jsonResponse = request.downloadHandler.text;

            try
            {
                ScoreData scoreData = JsonUtility.FromJson<ScoreData>(jsonResponse);

                callback(scoreData);
            }
            catch (Exception ex)
            {
                Debug.LogError("Error during deserialization: " + ex.Message);
            }
        }
        else
        {
            Debug.LogError("Failed to fetch data: " + request.error);
        }
    }

    public IEnumerator GetScoresByGameMode(string gameMode, Action<List<ScoreData>> callback)
    {
        UnityWebRequest request = UnityWebRequest.Get(baseUrl + "/" + gameMode);
        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            string jsonResponse = request.downloadHandler.text;

            try
            {
                ScoreListWrapper scoreListWrapper = JsonUtility.FromJson<ScoreListWrapper>("{\"scores\":" + jsonResponse + "}");
                List<ScoreData> scores = scoreListWrapper.scores;
                scores.Sort((score1, score2) => score2.score.CompareTo(score1.score));
                callback(scores);
            }
            catch (Exception ex)
            {
                Debug.LogError("Error during deserialization: " + ex.Message);
            }
        }
        else
        {
            Debug.LogError("Failed to fetch data: " + request.error);
        }
    }

    public IEnumerator UpdatePlayerScores(string playerID)
    {
        UnityWebRequest request = UnityWebRequest.Get(baseUrl + "/player/" + playerID);
        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            string jsonResponse = request.downloadHandler.text;

            try
            {
                ScoreListWrapper scoreListWrapper = JsonUtility.FromJson<ScoreListWrapper>("{\"scores\":" + jsonResponse + "}");
                List<ScoreData> scores = scoreListWrapper.scores;

                foreach(ScoreData score in scores)
                {
                    if (score.playerName != steam.GetPlayerName() || score.playerImage != steam.GetBase64())
                    {

                        ScoreData newScoreData = new ScoreData
                        {
                            playerID = score.playerID,
                            playerName = steam.GetPlayerName(),
                            playerImage = steam.GetBase64(),
                            gameMode = score.gameMode,
                            score = score.score,
                            maxCombo = score.maxCombo,
                            date = score.date,
                            mods = score.mods
                        };

                        StartCoroutine(PutScore(newScoreData));
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogError("Error during deserialization: " + ex.Message);
            }
        }
        else
        {
            Debug.LogError("Failed to fetch data: " + request.error);
        }
    }

    #endregion

    #region POST

    public IEnumerator PostScore(ScoreData scoreData)
    {
        string jsonData = JsonUtility.ToJson(scoreData);

        UnityWebRequest request = new UnityWebRequest(baseUrl + "/" + scoreData.gameMode + "/" + scoreData.playerID, "POST");
        request.uploadHandler = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(jsonData));
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        using (request)
        {
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error posting score: " + request.error);
                Debug.LogError("Server response: " + request.downloadHandler.text);
            }
        }
    }

    #endregion

    #region PUT

    public IEnumerator PutScore(ScoreData scoreData)
    {
        string jsonData = JsonUtility.ToJson(scoreData);

        UnityWebRequest request = UnityWebRequest.Put(baseUrl + "/" + scoreData.gameMode + "/" + scoreData.playerID, jsonData);
        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            
        }
        else
        {
            Debug.LogError("Failed to put score: " + request.error);
        }
    }
    #endregion

    #region HELPER 

    public IEnumerator CheckIfScoreExists(ScoreData newScoreData)
    {
        UnityWebRequest request = UnityWebRequest.Get(baseUrl + "/" + newScoreData.gameMode + "/" + newScoreData.playerID);
        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            string jsonResponse = request.downloadHandler.text;

            if (!string.IsNullOrEmpty(jsonResponse))
            {
                try
                {
                    ScoreData existingScore = JsonUtility.FromJson<ScoreData>(jsonResponse);

                    if (existingScore.score <= newScoreData.score)
                    {
                        StartCoroutine(PutScore(newScoreData));
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogError("Error parsing score data: " + ex.Message);
                }
            }
            else
            {
                StartCoroutine(PostScore(newScoreData));
            }
        }
        else
        {
            StartCoroutine(PostScore(newScoreData));
        }
    }
    #endregion

    [System.Serializable]
    public class ScoreData
    {
        public string playerID;
        public string playerName;
        public string playerImage;
        public string gameMode;
        public int score;
        public int maxCombo;
        public string date;
        public bool[] mods;
    }

    [System.Serializable]
    public class ScoreListWrapper
    {
        public List<ScoreData> scores;
    }

    [System.Serializable]
    public class ScoreDataArrayWrapper
    {
        public ScoreData[] scores;
    }

}
