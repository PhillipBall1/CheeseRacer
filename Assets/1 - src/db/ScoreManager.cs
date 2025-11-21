using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Collections.Generic;
using System;
using System.IO;
using System.Text;
using System.Linq;
using Steamworks;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.UI;
using UnityEngine.SocialPlatforms.Impl;
using static DatabaseManager;

public class ScoreManager : MonoBehaviour
{
    private PlayerData playerData;
    private SteamProfile steam;
    private const string FileName = "scores.json";
    private string filePath;
    private List<ScoreData> localScores = new List<ScoreData>();
    private DatabaseManager dm;
    

    public GameObject[] leaderboards;

    private void Awake()
    {
        dm = FindObjectOfType<DatabaseManager>();
        playerData = FindObjectOfType<PlayerData>();
        steam = FindObjectOfType<SteamProfile>();
    }

    private void Start()
    {
        filePath = Path.Combine(Application.persistentDataPath, FileName);
        ChangeLeaderBoard(0);
        SetButtonsColor("local");
        StartCoroutine(LoadScores());
    }

    public IEnumerator AddScore(int score, int maxCombo, bool[] mods)
    {
        string playerID = steam.GetPlayerID();
        string playerName = steam.GetPlayerName();
        string playerImage = steam.GetBase64();
        string gameMode = GetGameMode(mods);

        ScoreData newScoreData = new ScoreData
        {
            playerID = playerID,
            playerName = playerName,
            playerImage = playerImage,
            gameMode = gameMode,
            score = score,
            maxCombo = maxCombo,
            date = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss"),
            mods = mods
        };

        yield return StartCoroutine(dm.CheckIfScoreExists(newScoreData));

        localScores.Add(newScoreData);
        localScores.Sort((score1, score2) => score2.score.CompareTo(score1.score));
        if (localScores.Count > 30) localScores.RemoveAt(30);

        GetUpdatedScores(gameMode);
        SaveScores();
    }

    #region LOCAL

    private void SaveScores()
    {
        try
        {
            string json = JsonUtility.ToJson(new ScoreListWrapper { scores = localScores }, true);
            File.WriteAllText(filePath, json);
        }
        catch (Exception ex)
        {
            Debug.LogError($"Failed to save scores: {ex.Message}");
        }
    }

    private IEnumerator LoadScores()
    {
        yield return new WaitForSeconds(3);

        if (File.Exists(filePath))
        {
            try
            {
                string json = File.ReadAllText(filePath);

                ScoreListWrapper scoreListWrapper = JsonUtility.FromJson<ScoreListWrapper>(json);
                List<ScoreData> scores = scoreListWrapper.scores;

                if (scoreListWrapper == null)
                {
                    Debug.LogError("Failed to deserialize the scores: wrapper is null.");
                    yield break;
                }

                if (scoreListWrapper.scores == null)
                {
                    Debug.LogError("Failed to load scores: scores list is null.");
                    yield break;
                }

                for (int i = 0; i < scoreListWrapper.scores.Count; i++)
                {
                    if (scoreListWrapper.scores[i].playerName != steam.GetPlayerName())
                    {
                        scoreListWrapper.scores[i].playerName = steam.GetPlayerName();
                    }

                    if (scoreListWrapper.scores[i].playerImage != steam.GetBase64())
                    {
                        scoreListWrapper.scores[i].playerImage = steam.GetBase64();
                    }
                }

                localScores = scoreListWrapper.scores;

                UpdateLeaderboardUI(localScores, true);
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to load scores: {ex.Message}");
            }
        }
        else
        {
            Debug.Log("No existing scores file found. Starting fresh.");
        }
    }
    #endregion

    #region HELPER

    private string GetGameMode(bool[] mods)
    {
        if (!mods[0] && !mods[1] && !mods[2]) return "vanilla";
        else if ( mods[0] && !mods[1] && !mods[2]) return "dt";
        else if (!mods[0] &&  mods[1] && !mods[2]) return "hd";
        else if (!mods[0] && !mods[1] &&  mods[2]) return "fp";

        return "multi";
    }


    private Transform GetLeaderboardChild(GameObject leaderboard)
    {
        return leaderboard.transform.GetChild(0).GetChild(0);
    }

    public void ChangeLeaderBoard(int num)
    {
        for(int i = 0; i < leaderboards.Length; i++)
        {
            if (i == num)
            {
                leaderboards[i].GetComponent<CanvasGroup>().alpha = 1;
                leaderboards[i].GetComponent<CanvasGroup>().blocksRaycasts = true;
                leaderboards[i].GetComponent<CanvasGroup>().interactable = true;
            }
            else
            {
                leaderboards[i].GetComponent<CanvasGroup>().alpha = 0;
                leaderboards[i].GetComponent<CanvasGroup>().blocksRaycasts = false;
                leaderboards[i].GetComponent<CanvasGroup>().interactable = false;
            }

        }
    }

    private void UpdateLeaderboardUI(List<ScoreData> scores, bool local)
    {
        if (local)
        {
            localScores.Sort((score1, score2) => score2.score.CompareTo(score1.score));
            ChangeLeaderBoard(0);
            playerData.UpdateLeaderboard(scores, GetLeaderboardChild(leaderboards[0]));
        }
        else
        {
            ChangeLeaderBoard(1);
            playerData.UpdateLeaderboard(scores, GetLeaderboardChild(leaderboards[1]));
        }
    }

    public void SetButtonsColor(string button)
    {
        Transform parent = leaderboards[0].transform.parent;
        List< Transform> buttons = new List<Transform>();

        foreach(Transform trans in parent.Find("Buttons"))
        {
            buttons.Add(trans);
        }

        for (int i = 0; i < buttons.Count; i++)
        {
            if (buttons[i].name == button) buttons[i].GetComponent<Image>().color = Color.green;
            else buttons[i].GetComponent<Image>().color = Color.white;
        }
    }

    public void GetUpdatedScores(string gameMode)
    {
        SetButtonsColor(gameMode);
        if (gameMode == "local") UpdateLeaderboardUI(localScores, true);
        else StartCoroutine(dm.GetScoresByGameMode(gameMode, scores => UpdateLeaderboardUI(scores, false)));
    }
    #endregion
}

