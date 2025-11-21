using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "NewPlaylist", menuName = "Playlist")]
public class SongsPlaylist : ScriptableObject
{
    public string backgroundName;
    public string playlistName;
    public List<AudioClip> songs;
    public float bassThreshhold;

    public void InstanceSongs()
    {
        songs = new List<AudioClip>();
    }

    public void AddSong(AudioClip song)
    {
        songs.Add(song);
    }

    public void ClearSongs()
    {
        songs.Clear();
    }

    public Sprite GetBackground()
    {
        return Resources.Load<Sprite>($"Backgrounds/{backgroundName}");
    }

    public string ToJson()
    {
        if (songs == null)
        {
            Debug.LogWarning("Playlist songs list is null. Initializing empty list.");
            songs = new List<AudioClip>();
        }

        var songPaths = new List<string>();
        foreach (var song in songs)
        {
            if (song != null)
            {
                songPaths.Add(song.name);
            }
            else
            {
                songPaths.Add(string.Empty);
            }
        }

        var data = new PlaylistData
        {
            playlistName = this.playlistName,
            background= this.backgroundName,
            bassThreshold = this.bassThreshhold,
            songPaths = songPaths.ToArray()
        };

        string json = JsonUtility.ToJson(data, true);

        Debug.Log("Generated JSON: " + json);

        return json;
    }



    public void FromJson(string json)
    {

        var data = JsonUtility.FromJson<PlaylistData>(json);

        this.playlistName = data.playlistName;
        this.bassThreshhold = data.bassThreshold;
        this.backgroundName = data.background;

        if (this.songs == null)
        {
            this.InstanceSongs();
        }
        else
        {
            this.songs.Clear();
        }

        foreach (string songName in data.songPaths)
        {
            if (string.IsNullOrWhiteSpace(songName))
            {
                Debug.LogWarning("Empty song name found in JSON.");
                continue;
            }

            AudioClip clip = Resources.Load<AudioClip>(songName);
            if (clip != null)
            {
                this.AddSong(clip);
            }
            else
            {
                Debug.LogWarning("Song not found in Resources: " + songName);
            }
        }
    }

    [System.Serializable]
    private class PlaylistData
    {
        public string playlistName;
        public string background; 
        public string[] songPaths;
        public float bassThreshold;
    }
}