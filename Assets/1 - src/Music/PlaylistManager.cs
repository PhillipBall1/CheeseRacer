using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

public class PlaylistManager : MonoBehaviour
{
    public GameObject playlistPrefab;
    public Transform contentParent;
    public SongsPlaylist[] playlists;
    private AudioManager am;

    private void Awake()
    {
        am = FindObjectOfType<AudioManager>();
        InstantiatePlaylists();
    }

    private void InstantiatePlaylists()
    {
        for (int i = 0; i < playlists.Length; i++)
        {
            GameObject obj = Instantiate(playlistPrefab, contentParent);

            Sprite loadedSprite = playlists[i].GetBackground();
            obj.transform.GetChild(1).GetComponent<Image>().sprite = loadedSprite;
            obj.transform.GetChild(2).GetComponent<TMP_Text>().text = playlists[i].playlistName;
            obj.GetComponent<PlaylistUI>().playlist = playlists[i];
            obj.GetComponent<Button>().onClick.AddListener(() => am.SetSongs(obj.GetComponent<PlaylistUI>()));
        }

        UpdateUI();
    }


    public void InstantiatePlaylist(SongsPlaylist playList)
    {
        GameObject obj = Instantiate(playlistPrefab, contentParent);

        Sprite loadedSprite = playList.GetBackground();
        obj.transform.GetChild(1).GetComponent<Image>().sprite = loadedSprite;
        obj.transform.GetChild(2).GetComponent<TMP_Text>().text = playList.playlistName;
        obj.GetComponent<PlaylistUI>().playlist = playList;
        obj.GetComponent<Button>().onClick.AddListener(() => am.SetSongs(obj.GetComponent<PlaylistUI>()));
        am.UpdateAllPlaylists();
    }

    public void UpdateUI()
    {
        foreach(Transform child in contentParent)
        {
            if(child.GetComponent<PlaylistUI>().playlist == null) Destroy(child.gameObject);
        }
    }
}
