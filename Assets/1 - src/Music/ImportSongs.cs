using SFB;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

public class ImportSongs : MonoBehaviour
{
    private string importedSongsPath;
    private CreatePlaylist createPlaylist;

    private void Awake()
    {
        createPlaylist = GetComponent<CreatePlaylist>();
        importedSongsPath = Path.Combine(Application.persistentDataPath, "ImportedSongs");

        if (!Directory.Exists(importedSongsPath))
        {
            Directory.CreateDirectory(importedSongsPath);
        }
    }

    public void ImportSongButton()
    {
        var paths = StandaloneFileBrowser.OpenFilePanel("Select Song(s)", "", "", true);

        if (paths.Length > 0) StartCoroutine(ImportSong(paths));
    }

    private IEnumerator ImportSong(string[] paths)
    {
        foreach (string path in paths)
        {
            if (!string.IsNullOrEmpty(path) && IsSupportedFormat(path))
            {
                string savedPath = SaveSongToPersistentData(path);

                if (!string.IsNullOrEmpty(savedPath))
                {
                    yield return StartCoroutine(ValidateAudioClip(savedPath));
                }
            }
            else
            {
                Debug.LogError($"Unsupported file format: {path}");
            }
        }

        yield return new WaitForSeconds(0.5f);
        createPlaylist.UpdateImportedSongs();
    }

    private string SaveSongToPersistentData(string filePath)
    {
        try
        {
            string fileName = Path.GetFileName(filePath);
            string destinationPath = Path.Combine(importedSongsPath, fileName);

            if (!Directory.Exists(importedSongsPath))
            {
                Directory.CreateDirectory(importedSongsPath);
            }

            File.Copy(filePath, destinationPath, true);
            Debug.Log($"Song imported: {fileName}");
            return destinationPath;
        }
        catch (IOException ex)
        {
            Debug.LogError($"Failed to import song: {ex.Message}");
            return null;
        }
    }

    private IEnumerator ValidateAudioClip(string filePath)
    {
        using (UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip("file://" + filePath, AudioType.MPEG))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success ||
                DownloadHandlerAudioClip.GetContent(www) == null)
            {
                Debug.LogError($"Invalid audio file, deleting: {filePath}");
                File.Delete(filePath);
            }
        }
    }

    public void GetImportedSongs(System.Action<AudioClip[]> callback)
    {
        string[] songFiles = Directory.GetFiles(importedSongsPath, "*.mp3");
        AudioClip[] audioClips = new AudioClip[songFiles.Length];
        int loadedCount = 0;

        for (int i = 0; i < songFiles.Length; i++)
        {
            int index = i;

            StartCoroutine(LoadAudioClipCoroutine(songFiles[index], clip =>
            {
                audioClips[index] = clip;

                if (clip != null)
                {
                    string fileName = Path.GetFileNameWithoutExtension(songFiles[index]);
                    clip.name = fileName;
                }
                loadedCount++;

                if (loadedCount == songFiles.Length)
                {
                    callback(audioClips);
                }
            }));
        }
    }

    private IEnumerator LoadAudioClipCoroutine(string filePath, System.Action<AudioClip> callback)
    {
        using (UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip("file://" + filePath, AudioType.MPEG))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"Failed to load audio clip from {filePath}: {www.error}");
                DeleteInvalidFile(filePath);
                callback(null);
            }
            else
            {
                AudioClip clip = DownloadHandlerAudioClip.GetContent(www);

                if (clip == null || clip.loadState != AudioDataLoadState.Loaded)
                {
                    Debug.LogError($"Unsupported or corrupt audio format: {filePath}");
                    DeleteInvalidFile(filePath);
                    callback(null);
                }
                else
                {
                    callback(clip);
                }
            }
        }
    }

    private void DeleteInvalidFile(string filePath)
    {
        string fileName = Path.GetFileName(filePath);

        ObstacleAssets.Instance.CreatePopup($"The song \"{fileName}\" was invalid and removed.", "GlobalPopup", 15);

        if (File.Exists(filePath))
        {
            try
            {
                File.Delete(filePath);
                Debug.Log($"Deleted invalid audio file: {filePath}");
            }
            catch (IOException ex)
            {
                Debug.LogError($"Failed to delete file {filePath}: {ex.Message}");
            }
        }
    }

    private bool IsSupportedFormat(string filePath)
    {
        string ext = Path.GetExtension(filePath).ToLower();
        return ext == ".mp3" || ext == ".wav" || ext == ".ogg";
    }
}
