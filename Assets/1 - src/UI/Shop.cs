using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static PlayerData;
using static UIManager;

public class Shop : MonoBehaviour
{
    public Transform shopDisplayParent;
    public TMP_Text purchaseText;
    public Transform buttonsParent;
    public GameObject itemPrefab;

    private Transform puchasePrompt;
    private Transform currentPurchase;
    private PlayerData playerData;
    private PlayerInGame coinData;
    private Wardrobe wardrobe;
    private UIManager uim;

    private ItemType itemType;

    private void Start()
    {
        playerData = FindObjectOfType<PlayerData>();
        puchasePrompt = purchaseText.transform.parent;
        coinData = FindObjectOfType<PlayerInGame>();
        wardrobe = FindObjectOfType<Wardrobe>();
        uim = FindObjectOfType<UIManager>();
        GenerateShop("Model");
    }

    public void PromptPurchase(Transform obj, ItemType type)
    {
        string cleanString = obj.Find("Cost").GetComponent<TMP_Text>().text.Replace("$", "").Replace(",", "");

        int cost = Int32.Parse(cleanString);

        bool enoughMoney = playerData.playerItems.coins >= cost;

        if (!enoughMoney)
        {
            return;
        }

        puchasePrompt.gameObject.SetActive(enoughMoney);

        purchaseText.text = "Are you sure you want to purchase the " + obj.name + " " + type + " for " + uim.FormatMoney(cost) + "?";

        currentPurchase = obj;
        itemType = type;
    }

    public void PurchaseConfirmed()
    {
        playerData.playerItems.itemsOwned.Add(currentPurchase.name);

        string cleanString = currentPurchase.Find("Cost").GetComponent<TMP_Text>().text.Replace("$", "").Replace(",", "");

        int cost = Int32.Parse(cleanString);

        playerData.playerItems.coins -= cost;

        StartCoroutine(UpdateDisplay(0.5f));
        wardrobe.UpdateWardrobe(itemType.ToString());
        coinData.UpdateCoins();
    }

    public void GenerateShop(string typeString)
    {
        foreach(Transform child in shopDisplayParent)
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

        for (int i = 0; i < ObstacleAssets.Instance.itemDatabase.items.Count; i++)
        {
            Items item = ObstacleAssets.Instance.itemDatabase.items[i];

            if (item.type != type || item.cost <= 0) continue;

            GameObject itemButton = Instantiate(itemPrefab, shopDisplayParent);

            itemButton.name = item.itemName;

            itemButton.transform.Find("Rarity").GetComponent<Image>().color = item.borderColor;
            itemButton.transform.Find("Image").GetComponent<Image>().sprite = item.image;
            itemButton.transform.Find("Name").GetComponent<TMP_Text>().text = item.itemName;
            itemButton.transform.Find("Cost").GetComponent<TMP_Text>().text = uim.FormatMoney(item.cost);

            itemButton.GetComponent<Button>().onClick.AddListener(() => PromptPurchase(itemButton.transform, item.type));
        }

        StartCoroutine(UpdateDisplay(0.03f));
    }

    public IEnumerator UpdateDisplay(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);

        foreach (Transform child in shopDisplayParent)
        {
            for (int i = 0; i < playerData.playerItems.itemsOwned.Count; i++)
            {
                if (child.name == playerData.playerItems.itemsOwned[i])
                {
                    child.Find("Image").Find("Owned").gameObject.SetActive(true);
                    child.GetComponentInParent<Button>().enabled = false;
                }
            }
        }
    }

    public void ChangeImageColor(string type)
    {
        foreach(Transform child in buttonsParent)
        {
            child.GetChild(1).GetComponent<Image>().color = Color.black;

            if(child.name == type) child.GetChild(1).GetComponent<Image>().color = Color.yellow;
        }
    }
}
