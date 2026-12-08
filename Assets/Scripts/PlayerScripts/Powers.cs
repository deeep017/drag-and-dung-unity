using System.Collections;
using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class Powers : MonoBehaviour
{
    public Player Player;
    public GameObject power_upp;

    public Sprite sprite_pow;

    private BoxCollider2D boxCollider;
    public float buffertime = 10f;
    public float shutdownTime = 0;
    public int eAbilityUse = 5;

    //
    public bool active;
    public Vector3 motion;
    public float duration = 3f;
    public float lastShown = 0;
    RaycastHit2D hit;

    private void Start()
    {
        power_upp.AddComponent<SpriteRenderer>();
        power_upp.AddComponent<BoxCollider2D>();
        boxCollider = power_upp.GetComponent<BoxCollider2D>();
        power_upp.SetActive(false);
        Debug.Log("1");
    }


    private void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.E) && shutdownTime == 0 && eAbilityUse > 0 )
        {
            Debug.Log("10029");
            getPower();
            eAbilityUse --;
            shutdownTime += Time.deltaTime;
        }
        if (shutdownTime > buffertime)
        {
            shutdownTime = 0;
        }
        if (0 < shutdownTime && shutdownTime < buffertime)
        {
            shutdownTime += Time.deltaTime;
        }
        if(shutdownTime > duration)
        {
            Hide();
        }

        hit = Physics2D.BoxCast(transform.position, boxCollider.bounds.size, 0, new Vector2(0, Player.y), Mathf.Abs(Player.y * Time.deltaTime), LayerMask.GetMask());


        hit = Physics2D.BoxCast(transform.position, boxCollider.bounds.size, 0, new Vector2(Player.x, 0), Mathf.Abs(Player.x * Time.deltaTime), LayerMask.GetMask());

        
    }

    private void getPower()
    {
        if (!active)
        {
            Show();
            
        }
        Debug.Log(Time.time);

        //10   -  7 > 2
        if (Time.time - lastShown > duration)
        {
            Hide();
        }

    }

    public void Show()
    {
        active = true;
        lastShown = Time.time;
        power_upp.SetActive(active);
    }

    public void Hide()
    {
        active = false;
        power_upp.SetActive(active);
    }

    
}
    
     



