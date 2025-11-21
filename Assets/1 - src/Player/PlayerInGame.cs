using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.VFX;
using System.Runtime.CompilerServices;
using UnityEngine.UI;

public class PlayerInGame : MonoBehaviour
{
    public float health;
    public Transform healthBar;
	private PlayerMove movement;
	private InGame game;
	public TMP_Text coinsText;
    public GameObject coinPopup;
	public VisualEffect explosion;
	private List<GameObject> buttons;
	public GameObject scorePrefab;
	public GameObject scorePrefabParent;
    public TMP_InputField codeInput;
    public TMP_Text healthText;
	private PlayerData playerData;
	private UIManager uim;
	private ScoreManager sm;
    public Material healthBarMat;
    public Slider healthSlider;
    private float cameraHeight;

    private bool isTransitioning = false;
    private Transform popupParent;

    private float currentHealthValue;

    private Camera mainCamera;

    private void Awake()
    {
        HandleReferences();
    }

    void Start()
	{
        HandleUIInit();

        HandlePlayerInit();

    }

    void Update()
	{
        CameraFollow();

        HealthBarLogic();

        DeathLogic();
    }

    #region Init

    private void HandleReferences()
    {
        popupParent = GameObject.FindGameObjectWithTag("PopupParent").transform;
        mainCamera = Camera.main;
        sm = FindObjectOfType<ScoreManager>();
        uim = FindObjectOfType<UIManager>();
        game = FindObjectOfType<InGame>();

        movement = GetComponent<PlayerMove>();
        playerData = GetComponent<PlayerData>();
    }

    private void HandleUIInit()
    {
        buttons = new List<GameObject>();

        foreach (GameObject g in GameObject.FindGameObjectsWithTag("Hide"))
        {
            buttons.Add(g);
        }
    }

    private void HandlePlayerInit()
    {
        health = 35f;
        UpdateCoins();
        healthText.text = health.ToString();
        cameraHeight = PlayerPrefs.GetFloat("Height") == 0 ? 1 : PlayerPrefs.GetFloat("Height");
    }

    #endregion

    #region Game Start

    public void GameStartClicked()
    {
        game.practice = false;
        StartCoroutine(GameStart(1));
    }

    public IEnumerator GameStart(int stage)
    {
        Cursor.lockState = CursorLockMode.Locked;
        ButtonManagement(false);

        Color healthColor;

        healthColor = Color.Lerp(Color.red, Color.yellow, health / 50f);
        healthBarMat.SetColor("_EmissiveColor", new Color(healthColor.r * 150, healthColor.g * 150, healthColor.b * 150));
        yield return StartCoroutine(CameraTransitionToGame());

        game.stage = stage;
        movement.canMove = true;


        yield return new WaitForSeconds(0.2f);

        game.score = 0;
        game.playerMaxCombo = 0;
        game.distance = 500;
        var task = FindObjectOfType<AudioManager>().ChooseDifferentSongAsync();
        yield return new WaitUntil(() => task.IsCompleted);
    }

    public void PracticeStage(int stage)
    {
        game.practice = true;
        StartCoroutine(GameStart(stage));
    }

    #endregion

    #region Game End

    private void DeathLogic()
    {
        if (health <= 0) StartCoroutine(GameEnd());
        if (Input.GetKeyDown(KeyCode.Escape) && game.stage > 0) StartCoroutine(GameEnd());
    }

    public IEnumerator GameEnd()
    {
        HandlePlayer();

        yield return StartCoroutine(HandleBlocks());

        yield return StartCoroutine(HandleUI());

        HandleAudio();

        HandleCoins();

        HandleScore();
        
        yield return null;
    }

    private void HandleScore()
    {
        bool[] mods = { game.doubleTime, game.hidden, game.firstPerson };
        StartCoroutine(sm.AddScore(game.score, game.playerMaxCombo, mods));
    }

    private void HandlePlayer()
    {
        health = 33f;
        game.stage = 0;
        game.comboMultiplier = 1;
        Cursor.lockState = CursorLockMode.None;
        movement.canMove = false;
        transform.position = new Vector3(0, 0.6f, -0.6f);
        StartCoroutine(CameraTransitionToMenu());
    }

    private IEnumerator HandleBlocks()
    {
        foreach (Obstacle obstacle in FindObjectsOfType<Obstacle>())
        {
            game.obstaclePool.Return(obstacle.gameObject);
            obstacle.blockChanged = false;
        }

        yield return new WaitForSeconds(0.2f);
    }

    private IEnumerator HandleUI()
    {
        GameObject.FindGameObjectWithTag("UI").GetComponent<CanvasGroup>().alpha = 1;
        game.comboText.gameObject.SetActive(false);

        yield return new WaitForSeconds(0.2f);

        ButtonManagement(true);
    }

    private void HandleCoins()
    {
        GameObject g = Instantiate(coinPopup, GameObject.FindGameObjectWithTag("MenuMain").transform);
        g.GetComponent<TMP_Text>().text = "+ " + game.score / 100 + " coins";
        playerData.AddCoins(game.score / 100);

        UpdateCoins();
    }

    private void HandleAudio()
    {
        transform.Find("Audio").GetChild(1).GetComponent<AudioSource>().Stop();
    }

    #endregion

    #region Healthbar

    private void HealthBarLogic()
    {
        int healthInt = Mathf.RoundToInt(health);
        currentHealthValue = Mathf.Lerp(currentHealthValue, healthInt, Time.deltaTime * 10);
        healthSlider.value = Mathf.RoundToInt(currentHealthValue);
        healthText.text = healthInt.ToString();

        UpdateHealthBarColor();
    }

    public void UpdateHealthBarColor()
    {
        Color healthColor = Color.Lerp(Color.red, Color.green, health / 100f);

        if (health < 50f)
        {
            healthColor = Color.Lerp(Color.red, Color.yellow, health / 50f);
        }
        else if (health > 50f)
        {
            healthColor = Color.Lerp(Color.yellow, Color.green, (health - 50f) / 50f);
        }

        healthBarMat.SetColor("_EmissiveColor", new Color(healthColor.r * 150, healthColor.g * 150, healthColor.b * 150));
    }
    #endregion

    #region CAMERA

    private void CameraFollow()
    {
        if (isTransitioning || mainCamera == null) return;

        if (game.stage == 0)
        {
            mainCamera.transform.position = new Vector3(0, 2.5f * cameraHeight, -1.5f);
            mainCamera.transform.rotation = Quaternion.Euler(90, 180, 0);
        }
        else
        {
            Vector3 playerPos = transform.position;
            Vector3 thirdPersonView = new Vector3(playerPos.x, playerPos.y + (cameraHeight * 2), playerPos.z + (cameraHeight * 2.5f));
            Vector3 firstPersonView = new Vector3(playerPos.x, playerPos.y, playerPos.z - 0.15f);

            Vector3 targetPos = game.firstPerson ? firstPersonView : Vector3.Lerp(mainCamera.transform.position, thirdPersonView, Time.deltaTime * 16f);

            mainCamera.transform.position = targetPos;
            mainCamera.transform.rotation = Quaternion.Euler(20, 180, 0);
        }
    }

    IEnumerator CameraTransitionToGame()
    {
        isTransitioning = true;

        float duration = 1f;
        float elapsedTime = 0f;

        Vector3 startPosition = Camera.main.transform.position;
        Quaternion startRotation = Camera.main.transform.rotation;

        Vector3 targetPosition = new Vector3(transform.position.x, transform.position.y + (cameraHeight * 2), transform.position.z + (cameraHeight * 2.5f));
        Quaternion targetRotation = Quaternion.Euler(20, 180, 0);

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / duration);

            Camera.main.transform.position = Vector3.Lerp(startPosition, targetPosition, t);
            Camera.main.transform.rotation = Quaternion.Slerp(startRotation, targetRotation, t);

            yield return null;
        }

        isTransitioning = false;
    }


    public IEnumerator CameraTransitionToMenu()
    {
        isTransitioning = true;

        float duration = 1f;
        float elapsedTime = 0f;

        Vector3 startPosition = Camera.main.transform.position;
        Quaternion startRotation = Camera.main.transform.rotation;

        Vector3 targetPosition = new Vector3(0, 2.5f * cameraHeight, -1.5f);
        Quaternion targetRotation = Quaternion.Euler(90, 180, 0);

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / duration);

            Camera.main.transform.position = Vector3.Lerp(startPosition, targetPosition, t);
            Camera.main.transform.rotation = Quaternion.Slerp(startRotation, targetRotation, t);

            yield return null;
        }

        isTransitioning = false;
    }

    public void SetCameraHeight(float height)
    {
        cameraHeight = height;
    }

    #endregion

    #region Helper

    private void ButtonManagement(bool show)
    {
        foreach (GameObject g in buttons)
        {
            g.SetActive(show);
        }
    }

    public void UpdateCoins()
    {
        if (playerData == null) return;
        coinsText.text = uim.FormatMoney(playerData.playerItems.coins);
    }

    public void EnterCoinsCode()
    {
        if (codeInput.text == "") return;
        if (playerData == null) return;
        if(codeInput.text.ToLower() == "crgamedev") playerData.playerItems.coins += 10000;

        UpdateCoins();
    }

    #endregion

}
