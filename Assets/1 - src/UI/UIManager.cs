using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public GameObject trailPrefab;

    private Shop shop;
    private Wardrobe wardrobe;
    private bool shopOpen = false;
    private bool settingsOpen = false;
    private bool wardrobeOpen = false;
    private bool modsOpen = false;
    private bool codesOpen = false;
    private bool languageOpen = false;

    private PlayerData playerData;


    private void Start()
    {
        Transform mainTransforms = transform.Find("Hidden");
        playerData = FindObjectOfType<PlayerData>();
        foreach (GameObject t in GameObject.FindGameObjectsWithTag("Menu"))
        {
            t.GetComponent<CanvasGroup>().alpha = 0;
            t.GetComponent<CanvasGroup>().blocksRaycasts = false;
            t.GetComponent<CanvasGroup>().interactable = false;
            shopOpen = false;
            settingsOpen = false;
            wardrobeOpen = false;
        }
        SettingMenus(0);
        shop = mainTransforms.Find("Shop").GetComponent<Shop>();
        wardrobe = mainTransforms.Find("Wardrobe").GetComponent<Wardrobe>();

        TMP_Text[] textComponents = FindObjectsOfType<TMP_Text>();

        foreach(TMP_Text text in textComponents)
        {
            if(text.GetType() == typeof(Text))
            {
                text.text = "What";
            }
            
        }
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            foreach(GameObject t in GameObject.FindGameObjectsWithTag("Menu"))
            {
                t.GetComponent<CanvasGroup>().alpha = 0;
                t.GetComponent<CanvasGroup>().blocksRaycasts = false;
                t.GetComponent<CanvasGroup>().interactable = false;
                shopOpen = false;
                settingsOpen = false;
                wardrobeOpen = false;
            }
        }
    }

    public void ModsClicked(CanvasGroup group)
    {
        modsOpen = !modsOpen;

        group.alpha = modsOpen ? 1 : 0;
        group.blocksRaycasts = modsOpen;
        group.interactable = modsOpen;
    }

    public void CodeClicked(CanvasGroup group)
    {
        codesOpen = !codesOpen;

        group.alpha = codesOpen ? 1 : 0;
        group.blocksRaycasts = codesOpen;
        group.interactable = codesOpen;
    }

    public void LanguageClicked(CanvasGroup group)
    {
        languageOpen = !languageOpen;

        group.alpha = languageOpen ? 1 : 0;
        group.blocksRaycasts = languageOpen;
        group.interactable = languageOpen;
    }

    public void SettingsClicked(CanvasGroup group)
    {
        settingsOpen = !settingsOpen;

        group.alpha = settingsOpen ? 1 : 0;
        group.blocksRaycasts = settingsOpen;
        group.interactable = settingsOpen;
    }

    public void ShopClicked(CanvasGroup group)
    {
        shopOpen = !shopOpen;
        group.alpha = shopOpen ? 1 : 0;
        group.blocksRaycasts = shopOpen;
        group.interactable = shopOpen;

        if(shopOpen) shop.GenerateShop("Model");
    }

    public void WardrobeClicked(CanvasGroup group)
    {
        wardrobeOpen = !wardrobeOpen;
        group.alpha = wardrobeOpen ? 1 : 0;
        group.blocksRaycasts = wardrobeOpen;
        group.interactable = wardrobeOpen;

        if(wardrobeOpen) wardrobe.UpdateWardrobe("Model");
    }

    public void SettingMenus(int setting)
    {
        Transform parent = transform.Find("Hidden").Find("Settings");
        int count = 0;
        foreach(Transform tran in parent.Find("Panels"))
        {
            bool active = setting == count;

            tran.GetComponent<CanvasGroup>().alpha = active ? 1 : 0;
            tran.GetComponent<CanvasGroup>().blocksRaycasts = active;
            tran.GetComponent<CanvasGroup>().interactable = active;
            parent.Find("Buttons").GetChild(count).GetChild(1).GetComponent<Image>().color = active ? Color.yellow : Color.black;
            count++;
        }
    }

    public void QuitClicked()
    {
        Application.Quit();
    }

    private void OnApplicationQuit()
    {
        playerData.SavePlayerItems(playerData.playerItems);
    }

    public static Color32 HexToColor32(string hex)
    {
        Color newColor;
        if (UnityEngine.ColorUtility.TryParseHtmlString(hex, out newColor))
        {
            return (Color32)newColor;
        }
        else
        {
            Debug.LogWarning("Invalid color string");
            return new Color32(255, 255, 255, 255); 
        }
    }

    public string FormatMoney(float amount)
    {
        return string.Format("${0:N0}", amount);
    }

    public enum ItemType
    {
        None,
        Trail,
        Sky,
        Model
    }
}
