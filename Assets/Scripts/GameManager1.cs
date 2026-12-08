using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager1 : MonoBehaviour
{
    public static GameManager1 Instance;
    


    public List<Sprite> playerSprites;
    public List<Sprite> weaponSprites;
    public List<int> weaponPrices;
    public List<int> xpTable;


    public Player player;
    public Weapon weapon;
    public Menu minuuu;
    //weapons
    public FloatingTextManager floatingTextManager;

    //logic
    public int Dollar;
    public int experience;

    private void Awake()
    {
        player.transform.position = GameObject.Find("spawnPoint").transform.position;

        if (GameManager1.Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        SceneManager.sceneLoaded += LoadState;
        DontDestroyOnLoad(gameObject);

    }
    //floating text
    public void ShowText(string msg, int fontSize, Color color, Vector3 position, Vector3 motion, float duration)
    {
        floatingTextManager.Show(msg,fontSize, color, position, motion, duration);
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            minuuu.GetComponent<Animator>().SetTrigger("show");
            StartCoroutine(WaitForSecondsRealtime(10));
            
        }

    }
    //upgrade weapon
    public bool TryUpgradeWeapon()
    {
        // is the weapon max level
        if(weaponPrices.Count <= weapon.weaponLevel)
        {
            return false;
        }

        if(Dollar >= weaponPrices[weapon.weaponLevel])
        {
            Dollar -= weaponPrices[weapon.weaponLevel];
            weapon.UpgradeWeapon();
            return true;
        }
        return false;
    }


    //experience sys
    public int GetCurrentLevel()
    {
        int r = 0;
        int add = 0;

        while(experience >= add)
        {
            add += xpTable[r];
            r++;

            if(r == xpTable.Count)
            {
                return r;
            }
        }

        return r;
    }

    public int GetXpToLevel(int lev)
    {
        int r = 0;
        int xp = 0;
        while (r < lev)
        {
            xp += xpTable[r];
            r++;
        }
        return xp;
    }

    public void GrantXP(int xp)
    {
        int currlevel = GetCurrentLevel();
        experience += xp;
        if(currlevel < GetCurrentLevel())
        {
            OnlevelUp();
        }
    }

    public void OnlevelUp()
    {
        player.OnLevelUp();
    }



    //Save state
    public void SaveState()
    {
        string s = "";

        s += "0" + "|";
        s += Dollar.ToString() + "|";
        s += experience.ToString() + "|";
        s += weapon.weaponLevel.ToString();
        PlayerPrefs.SetString("SaveState", s);
    }

    public void LoadState(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= LoadState;
        if (!PlayerPrefs.HasKey("SaveState"))
        {
            return;
        }
        string[] data = PlayerPrefs.GetString("SaveState").Split('|');

        //change player skin
        Dollar = int.Parse(data[1]);
         
        experience = int.Parse(data[2]);
        player.setLevel(GetCurrentLevel());

        weapon.setWeaponLevel(int.Parse(data[3]));
        
        //player.transform.position = GameObject.Find("spawnPoint").transform.position;
    }

    IEnumerator WaitForSecondsRealtime(float seconds)
    {
        yield return new WaitForSecondsRealtime(seconds);
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            minuuu.GetComponent<Animator>().SetTrigger("hide");

        }
    }



}
