using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : Collidable
{
    public int[] damagePoint = { 1, 2, 3, 4, 5, 6, 7 };
    public float[] pushForce = { 2.0f, 2.2f, 2.5f, 3f, 3.2f, 3.6f, 4f };

    public int weaponLevel = 0;
    public SpriteRenderer spriteRenderer;

    public Animator anim;
    private float cooldown = 0.5f;
    public float lastSwing;

    private int i = 0;
    public Sprite[] sprites;
    protected override void Start()
    {
        base.Start();
        anim = GetComponent<Animator>();
        
    }

    protected override void Update()
    {
        base.Update();

        if(Input.GetMouseButtonDown(0))
        {
            if(Time.time - lastSwing > cooldown)
            {
                lastSwing = Time.time;
                Swing();
            }
        }
    }

    private void Swing()
    {
        anim.SetTrigger("Swing");
    }
   /* protected void Upgrade()
    { 
        spriteRenderer.GetComponent<SpriteRenderer>().sprite = sprites[++i];
    }*/

    protected override void OnCollide(Collider2D collider)
    {
        if (collider.tag == "enemy")
        {
            if(collider.name == "Player")
            {
                return;
            }
            //create a new damage obj
            Damage dmg = new Damage
            {
                damageAmt = damagePoint[weaponLevel],
                origin = transform.position,
                pushForce = pushForce[weaponLevel],
            };


            collider.SendMessage("ReceiveDamage", dmg);

        }


    }

    public void UpgradeWeapon()
    {
        weaponLevel++;
        spriteRenderer.sprite = GameManager1.Instance.weaponSprites[weaponLevel];

        //change stats
    }

    public void setWeaponLevel(int level)
    {
        weaponLevel = level;
        spriteRenderer.sprite = GameManager1.Instance.weaponSprites[weaponLevel];

    }



}
