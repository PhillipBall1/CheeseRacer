using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UIManager;

public class Wardrobe : MonoBehaviour
{
    public GameObject wardrobePrefab;
    public Transform itemsParent;
    public Transform buttonsParent;
    public Transform equipPrompt;

    private PlayerMove player;
    private ItemDatabase database;
    private PlayerData playerData;

    private string itemString;
    private ItemType itemType;

    private void Awake()
    {
        player = FindObjectOfType<PlayerMove>();
        playerData = player.GetComponent<PlayerData>();
        database = ObstacleAssets.Instance.itemDatabase;
    }

    private void Start()
    {
        itemType = ItemType.Model;
        itemString = "";

        database.SortByPriceAscending();

        UpdateEquipped(ItemType.Model);
        UpdateEquipped(ItemType.Trail);
        UpdateEquipped(ItemType.Sky);
    }

    public void PromptEquipItem(string item, ItemType type)
    {
        TMP_Text text = equipPrompt.GetChild(0).GetComponent<TMP_Text>();

        text.text = "Do you want to equip the " + item + " " + type.ToString() + "?";

        itemString = item;
        itemType = type;

        equipPrompt.gameObject.SetActive(true);
    }

    public void UpdateItem()
    {
        switch (itemType)
        {
            case ItemType.Trail: playerData.playerItems.equippedTrail = itemString; break;
            case ItemType.Model: playerData.playerItems.equippedModel = itemString; break;
            case ItemType.Sky: playerData.playerItems.equippedSky = itemString; break;
        }
        UpdateEquipped(itemType);
        UpdateWardrobe(itemType.ToString());
        equipPrompt.gameObject.SetActive(false);
    }

    public void UpdateWardrobe(string typeString)
    {
        foreach(Transform child in itemsParent)
        {
            Destroy(child.gameObject);
        }
        ChangeImageColor(typeString);
        ItemType type = ItemType.None;

        switch (typeString)
        {
            case "Trail": type = ItemType.Trail; break;
            case "Model": type = ItemType.Model; break;
            case "Sky": type = ItemType.Sky; break;
        }

        for (int i = 0; i < playerData.playerItems.itemsOwned.Count; i++)
        {
            string itemString = playerData.playerItems.itemsOwned[i];

            Items item = database.GetItemByName(itemString);

            if (item == null) continue;

            if (item.type != type) continue;

            GameObject warPre = Instantiate(wardrobePrefab, itemsParent);
            warPre.GetComponent<Button>().onClick.AddListener(() => PromptEquipItem(item.itemName, type));
            warPre.transform.Find("BG").GetComponent<Image>().color = item.borderColor;
            warPre.transform.Find("Image").GetComponent<Image>().sprite = item.image;
            warPre.transform.Find("Name").GetComponent<TMP_Text>().text = item.itemName;

            switch (item.type) 
            {
                case ItemType.Model: warPre.transform.Find("Equipped").gameObject.SetActive(item.itemName == playerData.playerItems.equippedModel); break;
                case ItemType.Trail: warPre.transform.Find("Equipped").gameObject.SetActive(item.itemName == playerData.playerItems.equippedTrail); break;
                case ItemType.Sky:   warPre.transform.Find("Equipped").gameObject.SetActive(item.itemName == playerData.playerItems.equippedSky);   break;
            }
        }
    }

    private void UpdateEquipped(ItemType type)
    {
        foreach (Transform item in player.transform.Find(type.ToString()))
        {
            switch (type)
            {
                case ItemType.Model: item.gameObject.SetActive(item.name == playerData.playerItems.equippedModel); break;
                case ItemType.Trail: item.gameObject.SetActive(item.name == playerData.playerItems.equippedTrail); break;
                case ItemType.Sky:
                    bool active = item.name == playerData.playerItems.equippedSky;
                    item.gameObject.SetActive(active); 
                    if(active) playerData.UpdateSky(item.name);
                    break;
            }
        }
    }

    public void ChangeImageColor(string type)
    {
        foreach (Transform child in buttonsParent)
        {
            child.GetChild(1).GetComponent<Image>().color = Color.black;

            if (child.name == type) child.GetChild(1).GetComponent<Image>().color = Color.yellow;
        }
    }
}
