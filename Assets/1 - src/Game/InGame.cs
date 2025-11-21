using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Networking;

public class InGame : MonoBehaviour
{
	[Header("Speed Alterations")]
    public float speedSteepness = 6f;
    public float maxSpeed = 50f;
    public float speedOffset = 0.5f;
    public float speedRamp = 5f;

    [Header("Block Spawning Intervals")]
    [Tooltip("Higher = faster spawn rate")] public float spawnMultiplier = 0.97f;
    [Tooltip("Higher = faster spawn rate")] public float spawnInterval = 0.004f;
    [Tooltip("Lower  = faster spawn rate")] public float spawnRadius = 2f;

    [HideInInspector] public float speed;
    [HideInInspector] public float currentSpawnInterval = 1f;
    [HideInInspector] public float comboMultiplier = 1f;
    [HideInInspector] public int distance = 500;
    [HideInInspector] public int score = 0;
    [HideInInspector] public int stage = 0;
    [HideInInspector] public int playerMaxCombo = 0;
    [HideInInspector] public int playerCurrentCombo = 0;
    [HideInInspector] public bool hidden = false;
    [HideInInspector] public bool firstPerson = false;
    [HideInInspector] public bool doubleTime = false;
    [HideInInspector] public bool noDamage = false;
    [HideInInspector] public bool practice;


    [Header("UI")]
    public Transform obstacleParent;
	public Transform hiddenParent;
	public TMP_Text scoreText;
	public TMP_Text comboText;
	public TMP_Text comboMultiplierText;
	public TMP_Text fpsText;
    public AudioManager audioManager;
	public GameObject stageText;
    public Material comboMat;
	public Material blackMat;
    public Slider comboSlider;

    private CanvasGroup uiCanvasGroup;
    private bool switchingStages;
    private float spawnTimer = 1f;
    private PlayerInGame pig;
	private bool uiHidden = false;
    
    private float dtMultiplier = 1f;
    private float hiddenMultiplier = 1f;
	private float noDamageMultiplier = 1f;
	private float firstPersonMultiplier = 1f;

    private CanvasGroup comboCanvas;
    private CanvasGroup healthCanvas;

    private float currentSliderValue = 0f;

    public ObjectPool obstaclePool;

    private void Awake()
    {
        Application.targetFrameRate = 144;
        uiCanvasGroup = GameObject.FindGameObjectWithTag("UI").GetComponent<CanvasGroup>();
        pig = FindObjectOfType<PlayerInGame>();
    }

    private void Start()
	{
        obstaclePool = new ObjectPool(ObstacleAssets.Instance.setOne, 100, obstacleParent);
        score = distance - 500;
        comboText.gameObject.SetActive(false);
        comboMultiplier = 1f;
        comboCanvas = hiddenParent.Find("Combo").GetComponent<CanvasGroup>();
        healthCanvas = hiddenParent.Find("Health").GetComponent<CanvasGroup>();
        CalculateCombo();
        comboMat.SetColor("_EmissiveColor", new Color(Random.Range(20, 255), Random.Range(20, 255), Random.Range(20, 255)));
    }

	private void Update()
	{
        HandleUI();

        if (switchingStages || stage == 0) return;

        HandleSpawn();

        HandleText();

        HandleCombo();
    }

    #region Update Functions

    private void HandleText()
    {
        if (scoreText.text == "0") scoreText.gameObject.SetActive(false);
        else scoreText.gameObject.SetActive(true);

        scoreText.text = score.ToString();
    }

    private void HandleUI()
    {
        if (Input.GetKeyDown(KeyCode.Tab)) uiHidden = !uiHidden;

        uiCanvasGroup.alpha = uiHidden ? 0 : 1;

        comboCanvas.alpha = stage >= 1 ? 1 : 0;
        healthCanvas.alpha = stage >= 1 ? 1 : 0;
    }

    private void HandleSpawn()
    {
        currentSpawnInterval = CalculateInterval(distance);
        speed = CalculateSpeed(distance);

        if (doubleTime) speed *= 1.25f;

        spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0f)
        {
            SpawnObstacle(stage);

            spawnTimer = currentSpawnInterval;
        }

        if (distance - 500 == 0) return;

        if(stage == 3)
        {
            if((distance - 500) % 1200 == 0) StartCoroutine(IncrementStage());
        }
        else
        {
            if ((distance - 500) % 1500 == 0) StartCoroutine(IncrementStage());
        }
    }

    #endregion

    #region Combo

    private void HandleCombo()
    {
        comboText.gameObject.SetActive(true);

        comboText.text = (Mathf.Floor(comboMultiplier * 10) / 10.0f).ToString("F1") + "x";

        float fraction = comboMultiplier - Mathf.Floor(comboMultiplier);
        currentSliderValue = Mathf.Lerp(currentSliderValue, fraction, Time.deltaTime * 10);
        comboSlider.value = currentSliderValue;

        if (comboMultiplier < 2f) return;

        foreach (Transform obs in obstacleParent)
        {
            if (!obs.gameObject.activeSelf) continue;
            obs.GetComponent<Obstacle>().SetComboMaterial(comboMat);
        }
    }

    public void ChangeComboColor()
    {
        comboMat.SetColor("_EmissiveColor", new Color(Random.Range(20, 255), Random.Range(20, 255), Random.Range(20, 255)));
    }

    #endregion

    #region Stage

    private IEnumerator IncrementStage()
    {
        switchingStages = true;

        distance = 500;

        stage++;
        currentSpawnInterval = 0.1612752f;
        foreach (Obstacle obstacle in FindObjectsOfType<Obstacle>())
        {
            obstaclePool.Return(obstacle.gameObject);
            obstacle.blockChanged = false;
        }

        GameObject g = Instantiate(stageText);
        g.transform.position = new Vector3(-0.2f, 2, -45);
        g.GetComponent<TMP_Text>().text = "Stage " + stage;

        yield return new WaitForSeconds(4f);

        var task = audioManager.ChooseDifferentSongAsync();
        yield return new WaitUntil(() => task.IsCompleted);
        switchingStages = false;
    }

    private void Stage1(GameObject obs)
    {
        SetBlockScaleAndPosition(obs, RandomVector(0.7f, 1, 1));
    }
    private void Stage2(GameObject obs)
    {
        SetBlockScaleAndPosition(obs, RandomVector(0.5f, 3, 1));
    }
    private void Stage3(GameObject obs)
    {
        if(obs.transform.Find("Border") != null)
        {
            obs.transform.Find("Border").GetChild(1).gameObject.SetActive(false);
            obs.transform.Find("Border").GetChild(2).gameObject.SetActive(false);
        }
        SetBlockScaleAndPosition(obs, RandomVector(0.3f, 10, 0.7f, 20f));
    }
    private void Stage4(GameObject obs)
    {
        obs.transform.localScale = RandomVector(0.5f, 5, 1);
    }
    private void Stage5(GameObject obs)
    {
        obs.transform.rotation = Quaternion.Euler(90, 0, 0);
        obs.GetComponent<Obstacle>().directionChange = true;
        obs.transform.localScale = RandomVector(0.5f, 5, 1);
    }
    private void Stage6(GameObject obs)
    {
        obs.transform.localScale = RandomVector(0.5f, 7, 1);
        obs.transform.rotation = Quaternion.Euler(0, 0, Random.Range(-40, 40));
    }
    private void Stage7(GameObject obs)
    {
        int rand = Random.Range(0, 1000);

        if (rand > 5)
        {
            SetBlockScaleAndPosition(obs, RandomVector(0.5f, 3, 1));
            return;
        }

        int rand2 = Random.Range(0, 100);

        if (rand2 < 33)
        {
            obs.transform.localScale = new Vector3(6, 6, 1);
            obs.transform.localPosition = new Vector3(3.33f, 11f, Random.Range(1, -4));
        }
        else if (rand2 < 66)
        {
            obs.transform.localScale = new Vector3(6, 6, 1);
            obs.transform.localPosition = new Vector3(-3.33f, 11f, Random.Range(1, -4));
        }
        else
        {
            obs.transform.localScale = new Vector3(6, 6, 1);
            obs.transform.localPosition = new Vector3(-9.33f, 11f, Random.Range(1, -4));
        }
    }
    private void Stage8(GameObject obs)
    {
        SetBlockScaleAndPosition(obs, RandomVector(0.5f, 5, 1));
        obs.GetComponent<Obstacle>().speedMultiplier = Random.Range(1f, 1.50f);
    }
    private void Stage9(GameObject obs)
    {
        SetBlockScaleAndPosition(obs, RandomVector(0.5f, 1, 1));
        var pulsingObstacle = obs.AddComponent<PulsingObstacle>();
        pulsingObstacle.scaleSpeed = Random.Range(1f, 3f);
        pulsingObstacle.minScale = 0.5f;
        pulsingObstacle.maxScale = 2f;
    }
    private void Stage10(GameObject obs)
    {
        if(obs.GetComponent<PulsingObstacle>() != null) obs.GetComponent<PulsingObstacle>().enabled = false;

        SetBlockScaleAndPosition(obs, RandomVector(0.5f, 5, 1));
        obs.AddComponent<RotatingObstacle>().rotationSpeed = 30f;
        obs.GetComponent<RotatingObstacle>().rotateAxis = Random.Range(-1, 2);
    }
    private void Stage11(GameObject obs)
    {
        if (obs.GetComponent<RotatingObstacle>() != null) obs.GetComponent<RotatingObstacle>().enabled = false;
        if (obs.GetComponent<PulsingObstacle>() != null) obs.GetComponent<PulsingObstacle>().enabled = false;

        obs.transform.localScale = RandomVector(0.3f, 10000, 0.7f);
    }
    private void Stage12(GameObject obs)
    {
        if (obs.GetComponent<RotatingObstacle>() != null) obs.GetComponent<RotatingObstacle>().enabled = false;
        if (obs.GetComponent<PulsingObstacle>() != null) obs.GetComponent<PulsingObstacle>().enabled = false;

        obs.transform.localScale = RandomVector(0.3f, 1000, 0.7f);
        obs.transform.rotation = Quaternion.Euler(0, 0, Random.Range(-40, 40));
    }

    #endregion

    #region Spawn

    private void SpawnObstacle(int stage)
    {
        Vector3 randomPos = new Vector3(Random.Range(9.2f, -9.2f), 0.2f, Random.Range(-50, -52));

        if (!IsPositionValid(randomPos)) return;

        GameObject obs = obstaclePool.Get();

        Transform border = obs.transform.Find("Border");

        obs.transform.rotation = Quaternion.identity;
        obs.transform.position = randomPos;

        obs.GetComponent<Obstacle>().directionChange = false;

        if (border != null)
        {
            border.GetChild(1).gameObject.SetActive(true);
            border.GetChild(2).gameObject.SetActive(true);
        }

        switch (stage)
        {
            case 1: Stage1(obs); break;
            case 2: Stage2(obs); break;
            case 3: Stage3(obs); break;
            case 4: Stage4(obs); break;
            case 5: Stage5(obs); break;
            case 6: Stage6(obs); break;
            case 7: Stage7(obs); break;
            case 8: Stage8(obs); break;
            case 9: Stage9(obs); break;
            case 10: Stage10(obs); break;
            case 11: Stage11(obs); break;
            case 12: Stage12(obs); break;
        }

        if (pig.health < 100) pig.health += 0.05f;

        distance++;
        playerCurrentCombo++;
        comboMultiplier += 0.002f;

        if (playerCurrentCombo > playerMaxCombo) playerMaxCombo = playerCurrentCombo;

        if (!practice) score += Mathf.FloorToInt(stage * comboMultiplier * hiddenMultiplier * dtMultiplier * firstPersonMultiplier * noDamageMultiplier);
    }

    #endregion

    #region MODS

    public void HiddenActive(Image image)
    {
        hidden = !hidden;
        hiddenMultiplier = hidden ? 1.7f : 1.0f;
        image.color = hidden ? Color.green : Color.red;
        CalculateCombo();
    }

    public void DTActive(Image image)
    {
        doubleTime = !doubleTime;

        dtMultiplier = doubleTime ? 2.2f : 1.0f;
        image.color = doubleTime ? Color.green : Color.red;
        CalculateCombo();
    }

    public void FirstPersonActive(Image image)
    {
        firstPerson = !firstPerson;
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        player.GetComponent<PlayerMove>().SetFirstPerson(firstPerson);
        image.color = firstPerson ? Color.green : Color.red;
        firstPersonMultiplier = firstPerson ? 2.9f : 1f;
        CalculateCombo();
    }
    #endregion

    #region Helper

    private float CalculateSpeed(float distance)
    {
        float normalizedDistance = (distance - 500) / 2000;

        float growth = maxSpeed / (1 + Mathf.Exp(-speedSteepness * (normalizedDistance + speedOffset)));

        float ramp = normalizedDistance * speedRamp;

        return Mathf.Min(ramp + growth - 2, maxSpeed);
    }

    private void CalculateCombo()
    {
        float combo = hiddenMultiplier * dtMultiplier * firstPersonMultiplier * noDamageMultiplier;

        comboMultiplierText.text = combo.ToString();
    }

    public float CalculateInterval(float distance)
    {
        float B = 1 - spawnMultiplier;
        return spawnMultiplier * Mathf.Exp(-spawnInterval * distance) + B;
    }

    private Vector3 RandomVector(float first, float second, float third, float fourth = 1)
    {
        return new Vector3(Random.Range(first, third), Random.Range(fourth, second), Random.Range(first, third));
    }

    private bool IsPositionValid(Vector3 position)
    {
        foreach (Transform obstacleTransform in obstacleParent)
        {
            GameObject obstacle = obstacleTransform.gameObject;

            if (!obstacle.activeSelf) continue;

            if (Vector3.Distance(position, obstacle.transform.position) < spawnRadius)
            {
                return false;
            }
        }
        return true;
    }

    private void SetBlockScaleAndPosition(GameObject block, Vector3 newScale)
    {
        float originalHeight = 0.2f;

        float heightDifference = newScale.y - originalHeight;

        block.transform.localScale = newScale;

        block.transform.position += new Vector3(0, heightDifference / 2, 0);
    }

    #endregion
}
