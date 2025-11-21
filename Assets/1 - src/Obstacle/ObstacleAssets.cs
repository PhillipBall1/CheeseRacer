using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ObstacleAssets : MonoBehaviour
{
    public static ObstacleAssets Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    public GameObject[] setOne;
    public GameObject[] setTwo;
    public GameObject[] powerUp;
    public GameObject scorePrefab;

    public Transform personalLeaderBoardParent;
    public Transform globalLeaderBoardParent;

    public Sprite profilePicPlaceholder;


    public ItemDatabase itemDatabase;

    public AudioClip deathSoundEffect;
    public AudioClip heartSoundEffect;
    public AudioClip clickButton;

    public GameObject popUpText;

    public void CreatePopup(string text, string parent, int fadeTime = 1)
    {
        GameObject g = Instantiate(popUpText, GameObject.FindGameObjectWithTag(parent).transform);
        g.GetComponent<CanvasGroup>().alpha = 1;
        g.transform.GetChild(0).GetComponent<TMP_Text>().color = Color.white;
        g.transform.GetChild(0).GetComponent<TMP_Text>().text = text;
        g.GetComponent<FadeOut>().fadeTime = fadeTime;

    }

    public IEnumerator TextFade()
    {
        GameObject text = Instantiate(popUpText, GameObject.FindGameObjectWithTag("PopupParent").transform);
        float timeToFade = 1f;
       

        while(timeToFade > 0)
        {
            timeToFade -= Time.deltaTime;
            text.GetComponent<CanvasGroup>().alpha = timeToFade;
            if (timeToFade <= 0)
            {
                Destroy(text);
                yield return null;
            }
        }
        yield return null;
    }
}
