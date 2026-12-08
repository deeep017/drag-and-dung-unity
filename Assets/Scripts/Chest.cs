using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chest : Collectable
{
    public Sprite emptyChest;

    public int DOLLAR = 5;
    public GameManager1 game;
    protected override void OnCollide(Collider2D collider)
    {
        if(!collected)
        {
            collected = true;
            game.GetComponent<GameManager1>().Dollar += DOLLAR;
            GameManager1.Instance.ShowText("+ " + DOLLAR + " Dollar!", 25, Color.yellow, transform.position, Vector3.up * 25, 1.5f);
            GetComponent<SpriteRenderer>().sprite = emptyChest;
            Debug.Log(DOLLAR + " Peso granted");
        }
    }
}
