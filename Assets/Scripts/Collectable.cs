using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collectable :Collidable
{
    protected bool collected = false;

    protected override void OnCollide(Collider2D collider)
    {
        if(collider.name == "Player")
        {
            Debug.Log("YES");
            OnCollect();
        }
    }

    protected virtual void OnCollect()
    {
        collected = true;

    }
}
    
