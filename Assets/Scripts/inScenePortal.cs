using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class inScenePortal :MonoBehaviour
{
    public BoxCollider2D boxCollider;
    public Player player;

    public GameObject[] exits;
    public int i = 0;
    private void Start()
    {
        boxCollider = GetComponent<BoxCollider2D>();
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if(collider.name == "Player")
        {
            player.transform.position = exits[i].transform.position;
        }
    }

}
