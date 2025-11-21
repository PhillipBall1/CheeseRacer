using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public InGame manager;
    public PlayerInGame player;

    private float targetRMS = 0.2f;
    private AudioClip last;

    private AudioSource soundEffectsSource;
    private AudioSource musicSource;

    private float[] spectrum = new float[1024];
    public float bassThresholdMultiplier = 0.3f; 
    private float timeSinceLastKick = 0.0f;
    private float minTimeBetweenKicks = 0.2f;

    private int bassStartIndex = 0; 
    private int bassEndIndex = 2;

    private PlaylistUI songs;
    private PlaylistUI[] allPlaylists;
    private PlaylistUI currentPlaylist;

    public GameObject creditTextPrefab;

    private void Start()
    {
        soundEffectsSource = player.transform.Find("Audio").GetChild(0).GetComponent<AudioSource>();
        musicSource = player.transform.Find("Audio").GetChild(1).GetComponent<AudioSource>();
        allPlaylists = FindObjectsOfType<PlaylistUI>();
        currentPlaylist = allPlaylists[0];
        LoadSongs();
    }

    private void LoadSongs()
    {
        foreach (PlaylistUI list in allPlaylists)
        {
            if (list.transform.GetChild(2).GetComponent<TMP_Text>().text != PlayerPrefs.GetString("DefaultPlaylist")) continue;

            SetSongs(list);
        }

        if(songs == null) SetSongs(currentPlaylist);
    }

    void Update()
    {
        if (musicSource.isPlaying) DetectBassKick();
    }

    void DetectBassKick()
    {
        musicSource.GetSpectrumData(spectrum, 0, FFTWindow.BlackmanHarris);

        float bassLevel = 0;

        for (int i = bassStartIndex; i <= bassEndIndex; i++)
        {
            bassLevel += spectrum[i];
        }

        bassLevel /= (bassEndIndex - bassStartIndex + 1);

        float normalizedBassLevel = bassLevel / musicSource.volume;

        timeSinceLastKick += Time.deltaTime;

        if (normalizedBassLevel > bassThresholdMultiplier && timeSinceLastKick > minTimeBetweenKicks)
        {
            manager.ChangeComboColor();
            timeSinceLastKick = 0.0f;
        }
    }

    public async Task ChooseDifferentSongAsync()
    {
        musicSource.Stop();

        AudioClip song;
        do
        {
            song = songs.playlist.songs[UnityEngine.Random.Range(0, songs.playlist.songs.Count)];
        }
        while (song == last && songs.playlist.songs.Count > 1);

        musicSource.clip = song;

        Credit(song);
        
        await NormalizeVolumeInBackground(musicSource, targetRMS);

        last = song;
    }


    async Task NormalizeVolumeInBackground(AudioSource audioSource, float targetRMS)
    {
        AudioClip originalClip = audioSource.clip;
        float[] samples = new float[originalClip.samples * originalClip.channels];
        originalClip.GetData(samples, 0);

        float sumOfSquares = 0f;
        await Task.Run(() =>
        {
            foreach (var sample in samples)
            {
                sumOfSquares += sample * sample;
            }
        });

        float rms = Mathf.Sqrt(sumOfSquares / samples.Length);
        float targetGain = targetRMS / rms;

        await Task.Run(() =>
        {
            for (int i = 0; i < samples.Length; i++)
            {
                samples[i] *= targetGain;
            }
        });

        AudioClip normalizedClip = AudioClip.Create(originalClip.name + "_Normalized", originalClip.samples, originalClip.channels, originalClip.frequency, false);
        normalizedClip.SetData(samples, 0);
        audioSource.PlayOneShot(normalizedClip);
    }


    public void SetSongs(PlaylistUI songs)
    {
        allPlaylists = FindObjectsOfType<PlaylistUI>();
        PlayerPrefs.SetString("DefaultPlaylist", songs.transform.GetChild(2).GetComponent<TMP_Text>().text);
        this.songs = songs;
        bassThresholdMultiplier = songs.playlist.bassThreshhold;
        foreach(PlaylistUI list in allPlaylists)
        {
            list.transform.Find("Current").gameObject.SetActive(false);
        }

        songs.transform.Find("Current").gameObject.SetActive(true);
    }

    private void Credit(AudioClip song)
    {
        GameObject g = Instantiate(creditTextPrefab, GameObject.FindGameObjectWithTag("UI").transform);
        g.GetComponent<TMP_Text>().text = "Playing: " + song.name;
    }

    public void PlayAudioClip(AudioClip clip)
    {
        soundEffectsSource.PlayOneShot(clip);
    }

    public void TestMusic(AudioClip clip)
    {
        musicSource.Stop();
        musicSource.clip= clip;
        musicSource.Play();
    }

    public void UpdateAllPlaylists()
    {
        allPlaylists = FindObjectsOfType<PlaylistUI>();
    }

    public void RemovePlaylist(string playlistName)
    {
        for(int i = 0; i < allPlaylists.Length; i++)
        {
            if (playlistName == allPlaylists[i].playlist.playlistName) Destroy(allPlaylists[i].gameObject);
        }

        FindObjectOfType<PlaylistManager>().UpdateUI();
    }

    public List<AudioClip> GetAllSongs()
    {
        List<AudioClip> allSongs = new List<AudioClip>();

        foreach (PlaylistUI list in allPlaylists)
        {
            for (int i = 0; i < list.playlist.songs.Count; i++)
            {
                allSongs.Add(list.playlist.songs[i]);
            }
        }

        for (int i = 0; i < allSongs.Count; i++)
        {
            AudioClip curr = allSongs[i];
            for(int j = 0; j < allSongs.Count; j++)
            {
                AudioClip check = allSongs[j];
                if (curr.name == check.name && i != j)
                {
                    allSongs.RemoveAt(j);
                }
            }
        }

        return allSongs;
    }

    public AudioSource GetMusic()
    {
        return musicSource;
    }

    public AudioSource GetEffects()
    {
        return soundEffectsSource;
    }
}
