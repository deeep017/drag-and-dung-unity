using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Player : Mover
{
    public SpriteRenderer sprieRenderer;

    protected override void Start()
    {
        base.Start();
        sprieRenderer = GetComponent<SpriteRenderer>();

        DontDestroyOnLoad(gameObject);
    }
    private void FixedUpdate()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");
        UpdateMotor(new Vector3 (x, y, 0));
    }

    public void swapSprites(int skinNo)
    {   

        sprieRenderer.sprite = GameManager1.Instance.playerSprites[skinNo];
    }

    public void OnLevelUp()
    {
        maxHitPoints++;
        hitPoints = maxHitPoints;
    }

    public void setLevel(int level)
    {
        for (int i = 0; i < level; i++)
        {
            OnLevelUp();
        }
    }

}
