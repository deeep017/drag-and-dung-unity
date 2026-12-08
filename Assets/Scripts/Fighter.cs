using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fighter : MonoBehaviour
{
    public int hitPoints = 10;
    public int maxHitPoints = 10;
    public float pushRecoverySpeed = 1.0f;

    //immunity
    protected float immuneTime = 1.0f;
    protected float lastImmune;

    protected Vector3 pushDirection;

    protected virtual void ReceiveDamage(Damage dmg)
    {
        Vector3 text_pos = transform.position;
        if(Time.time - lastImmune > immuneTime)
        {
            lastImmune = Time.time;
            hitPoints -= dmg.damageAmt;
            pushDirection = (transform.position - dmg.origin).normalized * dmg.pushForce;
        }
        GameManager1.Instance.ShowText(dmg.damageAmt.ToString(),25,Color.red,text_pos,Vector3.zero,0.5f);

        
        if(hitPoints <= 0 )
        {
            hitPoints = 0;
            Death();
        }
    }

    protected virtual void Death()
    {

    }

}
