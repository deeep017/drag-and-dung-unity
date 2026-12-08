using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Menu : MonoBehaviour
{
    public Text levelText, hitpointText, DollarText, upgradeCostText, xpText;

    //logic
    private int currentCharacterSelection = 0;
    public Image characterSelectionSprite;
    public Image weaponSprite;
    public RectTransform xpBar;

    //character selection
    public void OnArrowClick(bool right)
    {
        if(right)
        {
            currentCharacterSelection++;

            //if we went too far away
            if(currentCharacterSelection == GameManager1.Instance.playerSprites.Count)
            {
                currentCharacterSelection = 0;
            }
            OnSelectionChanged();
        }
        else 
        {
            currentCharacterSelection--;

            //if we went too far away
            if (currentCharacterSelection < 0)
            {
                currentCharacterSelection = GameManager1.Instance.playerSprites.Count - 1;
            }
            OnSelectionChanged();

        }

    }

    private void OnSelectionChanged()
    {
        characterSelectionSprite.sprite = GameManager1.Instance.playerSprites[currentCharacterSelection];
        Debug.Log("443");

        GameManager1.Instance.player.swapSprites(currentCharacterSelection);
    }


    //weapon   Upgrade

    public void OnUpgradeClick()
    {
        if(GameManager1.Instance.TryUpgradeWeapon())
        {
            UpdateMenu();
        }
    }


    //update charcter info
    public void UpdateMenu()
    {
        //weapon
        weaponSprite.sprite = GameManager1.Instance.weaponSprites[GameManager1.Instance.weapon.weaponLevel];
        if (GameManager1.Instance.weapon.weaponLevel == GameManager1.Instance.weaponPrices.Count)
        {
            upgradeCostText.text = "Max";
        }
        else
        {
            upgradeCostText.text = GameManager1.Instance.weaponPrices[GameManager1.Instance.weapon.weaponLevel].ToString();
        }
        
        //meta

        hitpointText.text = GameManager1.Instance.player.hitPoints.ToString(); 
        DollarText.text = GameManager1.Instance.Dollar.ToString();
        levelText.text = GameManager1.Instance.GetCurrentLevel().ToString();

        //xpbar

        int currentLevel = GameManager1.Instance.GetCurrentLevel();
        if(currentLevel == GameManager1.Instance.xpTable.Count)
        {
            xpText.text = GameManager1.Instance.experience.ToString() + " total experience ";
            xpBar.localScale = Vector3.one;
        }

        else
        {
            int prevlevelXp = GameManager1.Instance.GetXpToLevel(currentLevel -1);
            int currlevelXp = GameManager1.Instance.GetXpToLevel(currentLevel );

            int diff = currlevelXp - prevlevelXp;
            int currXpintoLevel = GameManager1.Instance.experience - prevlevelXp;

            float completeRatio = (float)currXpintoLevel / (float)diff;
            xpBar.localScale = new Vector3(completeRatio,1,1);
            xpText.text = currXpintoLevel.ToString() + "/" +diff;

        }

    }


}
