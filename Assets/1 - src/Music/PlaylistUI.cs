using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

public class PlaylistUI : MonoBehaviour
{
    public SongsPlaylist playlist;

    public void DeletePlaylist()
    {
        string path = Path.Combine(Application.persistentDataPath, $"{playlist.playlistName}.json");

        if (File.Exists(path))
        {
            File.Delete(path);
            Debug.Log($"Playlist deleted: {path}");
        }
        else
        {
            Debug.LogWarning($"Playlist not found: {path}");
        }

        FindObjectOfType<AudioManager>().RemovePlaylist(playlist.playlistName);
    }
}
