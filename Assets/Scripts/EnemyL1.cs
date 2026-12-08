using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyL1 : Mover
{
    //experience
    public int xpValue = 1;

    //logic
    public float triggerLength = 1;
    public float chaseLength = 5;
    private bool chasing;
    private bool collidingWithPlayer;
    public Transform playerTransform;
    private Vector3 startingPosition;


    //hitbox
    private ContactFilter2D filter;
    private BoxCollider2D hitbox;
    private Collider2D[]hits = new Collider2D[10];


    protected override void Start()
    {
        base.Start();
        playerTransform = GameObject.Find("Player").transform;
        startingPosition = transform.position;
        hitbox = transform.GetChild(0).GetComponent<BoxCollider2D>();
    }

    private void FixedUpdate()
    {
        if (Vector3.Distance(playerTransform.position,startingPosition) < chaseLength)
        {
            if(Vector3.Distance(playerTransform.position, startingPosition) < triggerLength)
            {
                chasing = true;
            }

            if (chasing)
            {
                if (!collidingWithPlayer)
                {
                    UpdateMotor((playerTransform.position - transform.position).normalized);

                }
            }
            else
            {
                UpdateMotor(startingPosition - transform.position);
            }


        }

        else
        {
            UpdateMotor(startingPosition - transform.position);
            chasing = false;
        }


        //check for overlaps
        collidingWithPlayer = false;
        boxCollider.OverlapCollider(filter, hits);

        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i] == null)
            {
                continue;
            }

            if (hits[i].tag == "Fighter" && hits[i].name == "Player")
            {
                collidingWithPlayer = true;

            }
            //cleaning up array
            hits[i] = null;
        }

    }


    protected override void Death()
    {
        Destroy(gameObject);
        GameManager1.Instance.GrantXP(xpValue);
        GameManager1.Instance.ShowText("+" + xpValue + " xp", 30, Color.magenta, transform.position, Vector3.up * 40, 1f);
    }
}
