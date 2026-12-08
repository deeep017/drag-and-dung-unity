using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemyHItbox : Collidable
{

    public int damage = 1;
    public float pushForce = 2;

    protected override void OnCollide(Collider2D collider)
    {
        if(collider.tag == "Fighter" && collider.name == "Player")
        {
            Damage dmg = new Damage
            {
                damageAmt = damage,
                origin = transform.position,
                pushForce = pushForce,
            };


            collider.SendMessage("ReceiveDamage", dmg);

        }
    }
}
