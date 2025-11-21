using Steamworks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.UI;
using static DatabaseManager;


public class PlayerData : MonoBehaviour
{
    private string playerItemsFilePath;
    private string encryptionKey = Keys.ENCRYPTION_KEY;
    public Transform sliderParent;
    public Transform audioSliderParent;
    public Transform visualsSliderParent;
    public PlayerItems playerItems;
    public Transform waitForActionScreen;
    public HDRenderPipelineAsset[] renderqualities;
    public SupportedLanguages currentLanguage;

    private List<Transform> inputs;
    private TMP_Text sensitivityText;
    private TMP_Text fovText;
    private TMP_Text musicText;
    private TMP_Text soundEffectsText;
    private TMP_Text heightText;
    private TMP_Text bloomText;

    private Slider senseSlider;
    private Slider fovSlider;
    private Slider musicSlider;
    private Slider soundEffectsSlider;
    private Slider heightSlider;
    private Slider bloomSlider;
    private TMP_Dropdown qualityDropDown;
    private AudioManager am;
    private PlayerInGame pg;
    private PlayerMove pm;
    private Volume globalVolume;

    private string currentAction;

    private HDRISky hdriSky;

    private KeyCode forward;
    private KeyCode backward;
    private KeyCode left;
    private KeyCode right;

    [HideInInspector] public float moveSpeed;

    private void Awake()
    {
        HandleReferences();

        HandleItems();
    }

    private void Start()
    {
        HandleSliders();

        HandleInput();

        StartCoroutine(RotateSkyCoroutine());
    }

    #region Init

    private void HandleReferences()
    {
        am = FindObjectOfType<AudioManager>();
        pg = GetComponent<PlayerInGame>();
        pm = GetComponent<PlayerMove>();
        globalVolume = FindObjectOfType<DatabaseManager>().transform.GetChild(0).GetComponent<Volume>();
        
    }

    private void HandleItems()
    {
        playerItemsFilePath = Path.Combine(Application.persistentDataPath, "playerItems.dat");

        playerItems = LoadPlayerItems();

        UpdateSky(playerItems.equippedSky);
    }

    private void HandleSliders()
    {
        GetSliderSettings();

        senseSlider.value = PlayerPrefs.GetFloat("Sensitivity") != 0 ? PlayerPrefs.GetFloat("Sensitivity") : 5;
        fovSlider.value = PlayerPrefs.GetFloat("FoV") != 0 ? PlayerPrefs.GetFloat("FoV") : 70;
        musicSlider.value = PlayerPrefs.GetFloat("Music") != 0 ? PlayerPrefs.GetFloat("Music") : 0.5f;
        soundEffectsSlider.value = PlayerPrefs.GetFloat("Effects") != 0 ? PlayerPrefs.GetFloat("Effects") : 0.5f;
        heightSlider.value = PlayerPrefs.GetFloat("Height") != 0 ? PlayerPrefs.GetFloat("Height") : 1f;
        bloomSlider.value = PlayerPrefs.GetFloat("Bloom") != 0 ? PlayerPrefs.GetFloat("Bloom") : 0.3f;
        qualityDropDown.value = PlayerPrefs.GetInt("Quality") != 0 ? PlayerPrefs.GetInt("Quality") : 1;

        QualitySettings.SetQualityLevel(qualityDropDown.value);

        float roundedValueSense = Mathf.Round(senseSlider.value * 100f) / 100f;
        sensitivityText.text = roundedValueSense.ToString();

        fovText.text = fovSlider.value.ToString();

        float roundedValueMusic = Mathf.Round(musicSlider.value * 100f) / 100f;
        musicText.text = roundedValueMusic.ToString();

        float roundedValueEffects = Mathf.Round(soundEffectsSlider.value * 100f) / 100f;
        soundEffectsText.text = roundedValueEffects.ToString();

        float roundedValueHeight = Mathf.Round(heightSlider.value * 100f) / 100f;
        heightText.text = roundedValueHeight.ToString();

        float roundedValueBloom = Mathf.Round(bloomSlider.value * 100f) / 100f;
        bloomText.text = roundedValueBloom.ToString();

        pm.SetSpeed(senseSlider.value);
    }

    private void HandleInput()
    {
        inputs = new List<Transform>();
        forward = KeyCode.None;
        backward = KeyCode.None;
        left = KeyCode.None;
        right = KeyCode.None;
        foreach (Transform child in sliderParent)
        {
            if (child.name.Split(" ")[0] != "Input") continue;

            inputs.Add(child);

            SetKeycodes(child);
        }
    }

    private void SetKeycodes(Transform child)
    {
        string keyString = child.name.Split(" ")[1];
        string key = PlayerPrefs.GetString(keyString);
        KeyCode activeKey;
        if (Enum.TryParse(key, out activeKey))
        {
            switch (keyString)
            {
                case "Forward": forward = activeKey; break;
                case "Backward": backward = activeKey; break;
                case "Left": left = activeKey; break;
                case "Right": right = activeKey; break;
            }
        }
        else
        {
            switch (keyString)
            {
                case "Forward": forward = KeyCode.W; break;
                case "Backward": backward = KeyCode.S; break;
                case "Left": left = KeyCode.A; break;
                case "Right": right = KeyCode.D; break;
            }
        }

        child.Find("Button").GetChild(0).GetComponent<TMP_Text>().text = activeKey.ToString();
        child.Find("Button").GetComponent<Button>().onClick.AddListener(() => SetBind(child));
    }

    private void GetSliderSettings()
    {
        foreach (Transform slider in sliderParent)
        {

            switch (slider.name)
            {
                case "FoV":
                    fovSlider = slider.GetChild(0).GetComponent<Slider>();
                    fovText = slider.GetChild(1).GetComponent<TMP_Text>();
                    break;
                case "Height":
                    heightSlider = slider.GetChild(0).GetComponent<Slider>();
                    heightText = slider.GetChild(1).GetComponent<TMP_Text>();
                    break;
                case "Sensitivity":
                    senseSlider = slider.GetChild(0).GetComponent<Slider>();
                    sensitivityText = slider.GetChild(1).GetComponent<TMP_Text>();
                    break;
            }
        }

        foreach (Transform slider in visualsSliderParent)
        {

            switch (slider.name)
            {
                case "Bloom":
                    bloomSlider = slider.GetChild(0).GetComponent<Slider>();
                    bloomText = slider.GetChild(1).GetComponent<TMP_Text>();
                    break;
                case "Quality":
                    qualityDropDown = slider.GetChild(0).GetComponent<TMP_Dropdown>();
                    break;
            }
        }

        foreach (Transform slider in audioSliderParent)
        {
            switch (slider.name)
            {
                case "MusicSlider":
                    musicSlider = slider.GetChild(0).GetComponent<Slider>();
                    musicText = slider.GetChild(1).GetComponent<TMP_Text>();
                    break;
                case "SoundEffectsSlider":
                    soundEffectsSlider = slider.GetChild(0).GetComponent<Slider>();
                    soundEffectsText = slider.GetChild(1).GetComponent<TMP_Text>();
                    break;
            }
        }
    }

    #endregion

    #region Input

    public void SetBind(Transform child)
    {
        waitForActionScreen.gameObject.SetActive(true);
        currentAction = child.name.Split(" ")[1];
        StartCoroutine(WaitForKeyPress(child));
    }

    private IEnumerator WaitForKeyPress(Transform child)
    {
        while (!Input.anyKeyDown)
        {
            yield return null;
        }

        foreach (KeyCode key in Enum.GetValues(typeof(KeyCode)))
        {
            if (Input.GetKeyDown(key))
            {
                PlayerPrefs.SetString(currentAction, key.ToString());
                PlayerPrefs.Save();
                SetKeycodes(child);
                break;
            }
        }
        waitForActionScreen.gameObject.SetActive(false);
    }

    public KeyCode GetForwardKey()
    {
        return forward;
    }

    public KeyCode GetLeftKey()
    {
        return left;
    }

    public KeyCode GetBackwardKey()
    {
        return backward;
    }

    public KeyCode GetRightKey()
    {
        return right;
    }
    #endregion

    #region Settings

    public void LanguageChanged(string language)
    {
        Debug.Log("Starting to change the language to " + language);
        if (Enum.TryParse(language, out SupportedLanguages newLanguage))
        {
            Debug.Log("Recieved " + newLanguage.ToString() + " from Enum ");

            currentLanguage = newLanguage;

            TranslateTextObject[] textObjects = FindObjectsOfType<TranslateTextObject>();

            Debug.Log("Amount of text objects to change: " + textObjects.Length);

            foreach (var textObject in textObjects)
            {
                textObject.TranslateText(newLanguage);
            }
        }

        PlayerPrefs.SetString("Language", currentLanguage.ToString());
    }

    public void SensitivityChanged()
    {
        float roundedValue = Mathf.Round(senseSlider.value * 10f) / 10f;
        sensitivityText.text = roundedValue.ToString();
        pm.SetSpeed(senseSlider.value);
        PlayerPrefs.SetFloat("Sensitivity", senseSlider.value);
    }

    public void FoVChanged()
    {
        fovText.text = fovSlider.value.ToString();
        Camera.main.fieldOfView = fovSlider.value;
        PlayerPrefs.SetFloat("FoV", fovSlider.value);
    }

    public void MusicChanged()
    {
        float roundedValue = Mathf.Round(musicSlider.value * 100f) / 100f;
        musicText.text = roundedValue.ToString();
        am.GetMusic().volume = musicSlider.value;

        PlayerPrefs.SetFloat("Music", musicSlider.value);
    }

    public void SoundEffectsChanged()
    {
        float roundedValue = Mathf.Round(soundEffectsSlider.value * 100f) / 100f;
        soundEffectsText.text = roundedValue.ToString();
        am.GetEffects().volume = soundEffectsSlider.value;

        PlayerPrefs.SetFloat("Effects", soundEffectsSlider.value);
    }

    public void HeightChanged()
    {
        float roundedValue = Mathf.Round(heightSlider.value * 100f) / 100f;
        heightText.text = roundedValue.ToString();
        pg.SetCameraHeight(heightSlider.value);

        PlayerPrefs.SetFloat("Height", heightSlider.value);
    }

    public void BloomChanged()
    {
        Bloom bloom;
        float roundedValue = Mathf.Round(bloomSlider.value * 100f) / 100f;
        bloomText.text = roundedValue.ToString();
        if (globalVolume.profile.TryGet(out bloom))
        {
            bloom.intensity.value = bloomSlider.value;
        }
        PlayerPrefs.SetFloat("Bloom", bloomSlider.value);
    }

    public void QualityChanged()
    {
        PlayerPrefs.SetInt("Quality", qualityDropDown.value);
        QualitySettings.SetQualityLevel(qualityDropDown.value);
    }
    #endregion

    #region Player Items

    [System.Serializable]
    public class PlayerItems
    {
        public List<string> itemsOwned;
        public float coins;
        public string equippedTrail;
        public string equippedModel;
        public string equippedSky;

        public PlayerItems(List<string> items, float coins, string equippedTrail, string equippedModel, string equippedSky)
        {
            itemsOwned = items;
            this.coins = coins;
            this.equippedTrail= equippedTrail;
            this.equippedModel= equippedModel;
            this.equippedSky = equippedSky;
        }
    }

    public void SavePlayerItems(PlayerItems items)
    {
        string json = JsonUtility.ToJson(items);
        string encryptedData = Encrypt(json, encryptionKey);
        File.WriteAllText(playerItemsFilePath, encryptedData);
    }

    public PlayerItems LoadPlayerItems()
    {
        if (File.Exists(playerItemsFilePath))
        {
            string encryptedData = File.ReadAllText(playerItemsFilePath);
            string decryptedData = Decrypt(encryptedData, encryptionKey);

            PlayerItems items = JsonUtility.FromJson<PlayerItems>(decryptedData);

            if (!items.itemsOwned.Contains("American")) items.itemsOwned.Add("American");
            if (!items.itemsOwned.Contains("None")) items.itemsOwned.Add("None");
            if (!items.itemsOwned.Contains("No Sky")) items.itemsOwned.Add("No Sky");

            return JsonUtility.FromJson<PlayerItems>(decryptedData);
        }
        else
        {
            List<string> freshItems = new List<string>
            {
                "American",
                "None",
                "No Sky"
            };


            return new PlayerItems(
                freshItems,
                0,
                "None",
                "American",
                "No Sky"
                );
        }
    }

    public void AddCoins(float amt)
    {
        playerItems.coins += amt;
    }

    #endregion

    #region Leaderboards

    public void UpdateLeaderboard(List<ScoreData> players, Transform parent)
    {
        if (players == null) return;

        foreach (Transform child in parent)
            Destroy(child.gameObject);

        GenerateLeaderboard(players, parent);
    }

    private void GenerateLeaderboard(List<ScoreData> players, Transform parent)
    {
        int count = 1;
        foreach (ScoreData player in players)
        {
            Transform obj = Instantiate(ObstacleAssets.Instance.scorePrefab.transform, parent);

            obj.GetChild(0).GetComponent<Image>().sprite = !string.IsNullOrEmpty(player.playerImage)
                ? Base64ToSprite(player.playerImage)
                : ObstacleAssets.Instance.profilePicPlaceholder;

            obj.GetChild(1).GetComponent<TMP_Text>().text = player.playerName;
            obj.GetChild(2).GetComponent<TMP_Text>().text = player.score.ToString("N0");
            obj.GetChild(3).gameObject.SetActive(player.mods[0]);
            obj.GetChild(4).gameObject.SetActive(player.mods[1]);
            obj.GetChild(5).gameObject.SetActive(player.mods[2]);
            obj.Find("date").GetComponent<TMP_Text>().text = player.date;
            obj.Find("combo").GetComponent<TMP_Text>().text = $"{player.maxCombo:N0}x";
            obj.Find("rank").GetComponent<TMP_Text>().text = count.ToString();
            if(count <= 9)
            {
                obj.Find("rank").GetComponent<TMP_Text>().color = Color.yellow;
            }
            else
            {
                obj.Find("rank").GetComponent<TMP_Text>().color = Color.white;
            }
            count++;
        }
    }

    #endregion

    #region Helper

    public void UpdateSky(string sky)
    {
        Volume volume = null;

        foreach (Transform child in transform.Find("Sky"))
        {

            if (child.name != sky) continue;

            volume = child.GetComponent<Volume>();
        }

        volume.profile.TryGet(out hdriSky);
    }

    private void RotateSky()
    {
        if (hdriSky != null)
        {
            hdriSky.rotation.value += 0.4f * Time.deltaTime;

            if (hdriSky.rotation.value >= 360f) hdriSky.rotation.value -= 360f;
            else if (hdriSky.rotation.value < 0f) hdriSky.rotation.value += 360f;
        }
    }

    private IEnumerator RotateSkyCoroutine()
    {
        while (true)
        {
            if (hdriSky != null)
            {
                hdriSky.rotation.value = (hdriSky.rotation.value + 0.04f) % 360f;
            }
            yield return new WaitForSeconds(0.1f);
        }
    }

    public Sprite Base64ToSprite(string base64Image)
    {
        if (string.IsNullOrEmpty(base64Image))
        {
            return null;
        }

        byte[] imageBytes = System.Convert.FromBase64String(base64Image);
        Texture2D texture = new Texture2D(2, 2);
        texture.LoadImage(imageBytes);
        return Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
    }

    private string Encrypt(string data, string key)
    {
        byte[] keyArray = Encoding.UTF8.GetBytes(key);
        byte[] toEncryptArray = Encoding.UTF8.GetBytes(data);

        using (var aes = Aes.Create())
        {
            aes.Key = keyArray;
            aes.GenerateIV();
            byte[] iv = aes.IV;

            using (var encryptor = aes.CreateEncryptor(aes.Key, iv))
            {
                byte[] encryptedData = encryptor.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
                byte[] result = new byte[iv.Length + encryptedData.Length];
                Buffer.BlockCopy(iv, 0, result, 0, iv.Length);
                Buffer.BlockCopy(encryptedData, 0, result, iv.Length, encryptedData.Length);
                return Convert.ToBase64String(result);
            }
        }
    }

    private string Decrypt(string data, string key)
    {
        byte[] keyArray = Encoding.UTF8.GetBytes(key);
        byte[] toDecryptArray = Convert.FromBase64String(data);

        using (var aes = Aes.Create())
        {
            aes.Key = keyArray;
            byte[] iv = new byte[aes.BlockSize / 8];
            byte[] ciphertext = new byte[toDecryptArray.Length - iv.Length];
            Buffer.BlockCopy(toDecryptArray, 0, iv, 0, iv.Length);
            Buffer.BlockCopy(toDecryptArray, iv.Length, ciphertext, 0, ciphertext.Length);

            using (var decryptor = aes.CreateDecryptor(aes.Key, iv))
            {
                byte[] decryptedData = decryptor.TransformFinalBlock(ciphertext, 0, ciphertext.Length);
                return Encoding.UTF8.GetString(decryptedData);
            }
        }
    }

    #endregion

    #region Languages

    public enum SupportedLanguages
    {
        English,
        Hindi,
        Spanish,
        French,
        Portuguese,
        Russian,
        Indonesian,
        German,
        Italian
    }

    #endregion
}
