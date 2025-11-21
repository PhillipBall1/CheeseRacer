using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class CreatePlaylist : MonoBehaviour
{
    private AudioManager am;
    private SongsPlaylist playlist;
    public Sprite[] background;
    public TMP_InputField nameInput;
    public Transform songsParent;
    public Transform importedSongsParent;
    public Transform createPlaylistParent;
    public GameObject songPrefab;
    public GameObject songPrefab2;
    public GameObject playlistZone;
    public Button confirmButton;

    public Slider songSlider; 
    public TMP_Text songTimeText; 
    private bool isScrubbing = false;
    private AudioClip currentAudio;
    private Coroutine sliderCoroutine;
    public int playlistCount = 0;
    private ImportSongs imSongs;
    private List<string> backgroundSprites;

    private void Awake()
    {
        am = GetComponent<AudioManager>();
        imSongs = GetComponent<ImportSongs>();

        LoadCreatedPlaylists();
        LoadBackgroundSprites();
    }

    private void Start()
    {
        InstantiateSongs();
    }

    private void Update()
    {
        VerifyInputs();
    }

    #region INIT

    private void InstantiateSongs()
    {
        foreach (AudioClip clip in am.GetAllSongs())
        {
            CreateSongUI(clip, songsParent);
        }

        imSongs.GetImportedSongs(loadedSongs =>
        {
            foreach (AudioClip clip in loadedSongs)
            {
                CreateSongUI(clip, importedSongsParent);
            }
        });
    }


    public void UpdateImportedSongs()
    {
        foreach (Transform child in importedSongsParent)
        {
            Destroy(child.gameObject);
        }

        imSongs.GetImportedSongs(loadedSongs =>
        {
            foreach (AudioClip clip in loadedSongs)
            {
                CreateSongUI(clip, importedSongsParent);
            }
        });
    }

    private void CreateSongUI(AudioClip clip, Transform parent)
    {
        if (clip == null) return;

        GameObject g = Instantiate(songPrefab, parent);

        g.transform.GetComponent<Song>().song = clip;
        g.transform.GetChild(2).GetComponent<TMP_Text>().text = clip.name;

        g.transform.GetChild(1).GetComponent<Button>().onClick.AddListener(() => PlaySong(g.transform));
        g.transform.GetChild(1).GetComponent<Button>().onClick.AddListener(() => am.PlayAudioClip(ObstacleAssets.Instance.clickButton));

        g.transform.GetChild(0).GetComponent<Button>().onClick.AddListener(() => AddSong(g.transform));
        g.transform.GetChild(0).GetComponent<Button>().onClick.AddListener(() => am.PlayAudioClip(ObstacleAssets.Instance.clickButton));
    }



    #endregion

    #region Slider

    private void UpdateSlider()
    {
        if (!isScrubbing) 
        {
            songSlider.value = am.GetMusic().time;

            songTimeText.text = $"{FormatTime(am.GetMusic().time)} / {FormatTime(songSlider.maxValue)}";

            if (songSlider.value > songSlider.maxValue) StopMusic();
        }
    }

    public void OnSliderValueChanged()
    {
        isScrubbing = true;
    }

    public void OnSliderValueReleased()
    {
        am.GetMusic().time = songSlider.value;
        isScrubbing = false;
    }

    #endregion

    #region Buttons

    public void CreateNewPlaylist()
    {
        playlist = new SongsPlaylist();
        playlist.InstanceSongs();
        playlist.bassThreshhold = 0.03f;
        playlist.backgroundName = backgroundSprites[Random.Range(0, backgroundSprites.Count)];
        playlistZone.transform.GetChild(0).GetComponent<Image>().sprite = Resources.Load<Sprite>($"Backgrounds/{playlist.backgroundName}");
    }

    public void PlaySong(Transform parent)
    {
        foreach (Transform trans in songsParent)
        {
            trans.GetComponent<Image>().color = Color.black;
        }

        foreach (Transform trans in importedSongsParent)
        {
            trans.GetComponent<Image>().color = Color.black;
        }

        parent.GetComponent<Image>().color = Color.green;

        AudioClip song = parent.GetComponent<Song>().song;
        CancelInvoke(nameof(UpdateSlider));

        am.TestMusic(song);

        songSlider.maxValue = 100;
        songSlider.value = 0;
        songSlider.gameObject.SetActive(true);
        songTimeText.gameObject.SetActive(true);

        InvokeRepeating(nameof(UpdateSlider), 0, 0.1f);
    }

    public void AddSong(Transform parent)
    {
        AudioClip song = parent.GetComponent<Song>().song;
        if (playlist.songs.Contains(song)) return;

        GameObject g = Instantiate(songPrefab2, createPlaylistParent);
        g.transform.GetComponent<Song>().song = song;
        g.transform.GetChild(1).GetComponent<TMP_Text>().text = song.name;
        g.transform.GetChild(0).GetComponent<Button>().onClick.AddListener(() => RemoveSong(parent));
        g.transform.GetChild(0).GetComponent<Button>().onClick.AddListener(() => am.PlayAudioClip(ObstacleAssets.Instance.clickButton));

        playlist.AddSong(song);
    }

    private void RemoveSong(Transform parent)
    {
        AudioClip song = parent.GetComponent<Song>().song;

        foreach (Transform trans in createPlaylistParent)
        {
            if (trans.GetComponent<Song>().song.name == song.name)
            {
                Destroy(trans.gameObject);
            }
        }

        playlist.songs.Remove(song);

    }

    public void ConfirmPlaylist()
    {
        playlist.playlistName = nameInput.text;

        transform.GetComponent<PlaylistManager>().InstantiatePlaylist(playlist);

        foreach (Transform trans in createPlaylistParent) Destroy(trans.gameObject);
        SavePlaylist(playlist);
        playlist = null;
        StopMusic();
    }

    #endregion

    #region SAVE/LOAD

    public void SavePlaylist(SongsPlaylist playlist)
    {
        string json = playlist.ToJson();
        string path = Application.persistentDataPath + $"/{playlist.playlistName}.json";

        File.WriteAllText(path, json);
    } 

    public SongsPlaylist LoadPlaylist(string playlistName)
    {
        string path = Application.persistentDataPath + $"/{playlistName}.json";

        if (!File.Exists(path))
        {
            Debug.LogError($"No playlist file found with name: {playlistName}");
            return null;
        }

        string json = File.ReadAllText(path);

        SongsPlaylist playlist = ScriptableObject.CreateInstance<SongsPlaylist>();
        playlist.FromJson(json);

        return playlist;
    }

    public List<string> GetSavedPlaylists()
    {
        string path = Application.persistentDataPath;
        var files = Directory.GetFiles(path, "*.json");

        List<string> playlistNames = new List<string>();
        foreach (var file in files)
        {
            playlistNames.Add(Path.GetFileNameWithoutExtension(file));
        }

        return playlistNames;
    }

    private void LoadCreatedPlaylists()
    {
        List<string> saved = GetSavedPlaylists();

        if (saved == null) return;

        for (int i = 0; i < saved.Count; i++)
        {
            if (saved[i] == "scores") continue;

            SongsPlaylist playlist = LoadPlaylist(saved[i]);

            transform.GetComponent<PlaylistManager>().InstantiatePlaylist(playlist);
        }
    }
    #endregion

    #region Helper
    
    private void VerifyInputs()
    {
        if (playlist != null)
        {
            if (nameInput.text == "")
            {
                confirmButton.interactable = false;
            }
            else
            {
                confirmButton.interactable = true;
            }
        }
    }

    private void LoadBackgroundSprites()
    {
        backgroundSprites = new List<string>();

        Sprite[] sprites = Resources.LoadAll<Sprite>("Backgrounds");

        if (sprites.Length <= 0) return;

        for(int i = 0; i < sprites.Length; i++)
        {
            backgroundSprites.Add(sprites[i].name);
        }

    }

    public void StopMusic()
    {
        foreach (Transform trans in songsParent)
        {
            trans.GetComponent<Image>().color = Color.black;
        }
        CancelInvoke(nameof(UpdateSlider));
        am.GetMusic().Stop();
    }

    private string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);
        return $"{minutes}:{seconds:D2}";
    }

    #endregion
}
