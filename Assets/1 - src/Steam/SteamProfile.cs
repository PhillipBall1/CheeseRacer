using Steamworks;
using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class SteamProfile : MonoBehaviour
{
    private string playerName;
    private Texture2D playerAvatar;
    private string playerID;
    private bool purchaseInProgress;

    private DatabaseManager dm;

    private void Awake()
    {
        dm = FindObjectOfType<DatabaseManager>();
    }

    void Start()
    {
        if (SteamManager.Initialized)
        {
            playerName = SteamFriends.GetPersonaName();
            StartCoroutine(LoadSteamAvatar());
            playerID = SteamUser.GetSteamID().ToString();

            SteamAPI.RunCallbacks();
        }
        else
        {
            Debug.LogError("Steam API not initialized!");
        }

        StartCoroutine(dm.UpdatePlayerScores(playerID));
    }

    private IEnumerator LoadSteamAvatar()
    {
        int avatarHandle = SteamFriends.GetLargeFriendAvatar(SteamUser.GetSteamID());

        while (avatarHandle == -1)
        {
            yield return null;
            avatarHandle = SteamFriends.GetLargeFriendAvatar(SteamUser.GetSteamID());
        }
        uint width, height;
        bool success = SteamUtils.GetImageSize(avatarHandle, out width, out height);

        if (success)
        {
            byte[] imageData = new byte[4 * (int)width * (int)height];
            if (SteamUtils.GetImageRGBA(avatarHandle, imageData, 4 * (int)width * (int)height))
            {
                playerAvatar = new Texture2D((int)width, (int)height, TextureFormat.RGBA32, false);

                playerAvatar.LoadRawTextureData(imageData);

                for (int y = 0; y < height / 2; y++)
                {
                    Color[] topRow = playerAvatar.GetPixels(0, y, (int)width, 1);
                    Color[] bottomRow = playerAvatar.GetPixels(0, (int)height - y - 1, (int)width, 1);

                    playerAvatar.SetPixels(0, y, (int)width, 1, bottomRow);
                    playerAvatar.SetPixels(0, (int)height - y - 1, (int)width, 1, topRow);
                }

                playerAvatar.Apply();
            }
        }
    }

    public void PurchaseItem(string productID)
    {
        if (SteamManager.Initialized && !purchaseInProgress)
        {
            purchaseInProgress = true;
        }
    }

    public string GetPlayerName()
    {
        return playerName;
    }

    public Texture2D GetPlayerAvatar()
    {
        return playerAvatar;
    }

    public string GetPlayerID()
    {
        return playerID;
    }

    public string GetBase64()
    {
        return GetPlayerAvatar() != null ? Convert.ToBase64String(GetPlayerAvatar().EncodeToJPG()) : string.Empty;
    }

    private void OnApplicationQuit()
    {
        SteamAPI.Shutdown();
    }
}
