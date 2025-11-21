using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class Obstacle : MonoBehaviour
{
	private PlayerInGame player;
	public Vector3 direction = Vector3.forward;

	private InGame game;
	private AudioManager audioManager;
	public float speedMultiplier = 1;
	public bool directionChange;
	public bool stageObstacle;
	public bool blockChanged = false;
	private float stageTimer = 0f;

    private Material defaultMat;

    private void Awake()
    {
        defaultMat = GetComponent<MeshRenderer>().material;
    }


    void Start()
	{
		player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInGame>();
		game = GameObject.Find("Manager").GetComponent<InGame>();
		audioManager = game.audioManager;
    }

	void Update()
	{
		if (directionChange) direction = new Vector3(0, 1, 0);
		else if(stageObstacle) direction = Vector3.back;
        else direction = Vector3.forward;

		if(stageObstacle)
		{
			stageTimer += Time.deltaTime;

			if(stageTimer > 15f) Destroy(gameObject);
        }

        Vector3 movement = direction.normalized * game.speed * Time.deltaTime * speedMultiplier;
		transform.Translate(movement);

		if (!game.hidden) return;

		if (transform.position.z > -15)
		{
            GetComponent<MeshRenderer>().enabled = false;
			transform.Find("Border").gameObject.SetActive(false);
        }
	}

    public void SetComboMaterial(Material comboMat)
    {
        GetComponent<MeshRenderer>().material = comboMat;
    }

    public void ResetMaterial()
    {
        GetComponent<MeshRenderer>().material = defaultMat;
    }


    private void OnTriggerEnter(Collider other)
	{
		switch (other.tag)
		{
			case "Player":
				if (!game.noDamage) player.health -= 35;
				player.explosion.Play();
				game.comboMultiplier = game.comboMultiplier / 2f;
				if(game.comboMultiplier < 1) game.comboMultiplier = 1;
				game.playerCurrentCombo = 0;
				audioManager.PlayAudioClip(ObstacleAssets.Instance.deathSoundEffect);
                game.obstaclePool.Return(gameObject);
                break;
			case "Delete":
                game.obstaclePool.Return(gameObject);
                break;
			case "CloseCall": 
				game.comboMultiplier += 0.03f;
                ObstacleAssets.Instance.CreatePopup(RandomPopupText(), "PopupParent");
                break;
        }
	}

    private string RandomPopupText()
    {
        int n = Random.Range(0, 1000);

        if (n <= 300) return "Nooooooooo!";
        if (n > 300 && n <= 600) return "Yooooo!";
        if (n > 600 && n <= 800) return "Holy &%#$";
        if (n > 800 && n <= 999) return "What the %&#$";
        if (n > 999) return "AAAAHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHH";


        return "Close One";
    }
}
