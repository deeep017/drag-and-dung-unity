using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class Portal : Collidable
{
    public string[] sceneNames;
    public int k = 0;
    protected override void OnCollide(Collider2D collider)
    {
        if(collider.name == "Player")
        {
            GameManager1.Instance.SaveState();
            SceneManager.LoadScene(sceneNames[k]);
            k++;
        }
    }
}
