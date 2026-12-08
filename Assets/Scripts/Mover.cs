using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mover : Fighter
{
    protected BoxCollider2D boxCollider;
    protected Rigidbody2D body;
    protected Sprite[] sprite;

    protected Vector3 moveDelta;
    public float speedX = 1f;
    public float speedY = 0.75f;

    public float Health = 5;
    RaycastHit2D hit;

    public float x, y;
    int i = 0;
    protected virtual void Start()
    {
        boxCollider = GetComponent<BoxCollider2D>();
        body = GetComponent<Rigidbody2D>();
        body.freezeRotation = true;
    }



    protected virtual void UpdateMotor(Vector3 input)
    {
        moveDelta = input;

        if (Mathf.Abs(moveDelta.x) > Mathf.Abs(moveDelta.y))
        {
            // Move along the X-axis
            body.velocity = new Vector2(moveDelta.x * speedX, 0);
            moveDelta = new Vector3(moveDelta.x, 0, 0);
        }
        else
        {
            // Move along the Y-axis
            body.velocity = new Vector2(0, moveDelta.y * speedY);
            moveDelta = new Vector3(0, moveDelta.y, 0);
        }


        // Swap sprite direction 
        if (moveDelta.x < 0)
        {
            transform.localScale = new Vector3(-1f, 1f, 1);
        }
        else if (moveDelta.x > 0)
        {
            transform.localScale = new Vector3(1f, 1f, 1);
        }

        //add pushforce
        moveDelta += pushDirection;

        //reduce push force
        pushDirection = Vector3.Lerp(pushDirection, Vector3.zero, pushRecoverySpeed);

        hit = Physics2D.BoxCast(transform.position, boxCollider.bounds.size, 0, new Vector2(0, moveDelta.y), Mathf.Abs(moveDelta.y * Time.deltaTime), LayerMask.GetMask("NPC", "Blocking", "nonCollidable"));

        if(hit.collider == null)
        {
            transform.Translate(0, moveDelta.y * Time.deltaTime, 0);
        }

        hit = Physics2D.BoxCast(transform.position, boxCollider.bounds.size, 0, new Vector2(moveDelta.x, 0), Mathf.Abs(moveDelta.x * Time.deltaTime), LayerMask.GetMask("NPC", "Blocking", "nonCollidable"));


    }
}
