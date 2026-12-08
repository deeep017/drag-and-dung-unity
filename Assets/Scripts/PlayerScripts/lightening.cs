using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class lightening : MonoBehaviour
{
    public Player player;
    public ParticleSystem particleSystem;


    public float buffertime = 10f;
    public float shutdownTime = 0;
    public int eAbilityUse = 5;

    //
    public bool active;
    public Vector3 motion;
    public float duration = 3f;
    public float lastShown = 0;


    private void Start()
    {
        particleSystem.Stop();
    }   
    private void Update()
    {
        this.transform.localScale = new Vector3(player.transform.localScale.x / 10, player.transform.localScale.y / 10, player.transform.localScale.z / 10);
        if (Input.GetKeyDown(KeyCode.C) && shutdownTime == 0 && eAbilityUse > 0)
        {
            Debug.Log("1007");
            particleSystem.Play();
            eAbilityUse--;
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
        if (shutdownTime > duration)
        {
            particleSystem.Stop();
        }

    }

    public int damage = 1;
    public float pushForce = 2;


    private void OnParticleCollision(GameObject other)
    {
        Debug.Log("sgkbfj");
        if(gameObject.tag == "enemy")
        {
            Damage dmg = new Damage
            {
                damageAmt = damage,
                origin = transform.position,
                pushForce = pushForce,
            };
            Debug.Log("ss");


            other.SendMessage("ReceiveDamage", dmg);

        }
    }



    private GUIStyle customStyle;
    void OnGUI()
    {
        // Initialize your GUIStyle here
        if (customStyle == null)
        {
            customStyle = new GUIStyle(GUI.skin.label);
            customStyle.fontSize = 20;
            customStyle.normal.textColor = Color.red;
        }

    }




}