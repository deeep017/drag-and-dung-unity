using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FloatingTextManager : MonoBehaviour
{
    public GameObject textContainer;
    public GameObject textPrefab;

    private List<FloatingText> floatingTexts = new List<FloatingText>();

    private void Update()
    {
        foreach(FloatingText txt in floatingTexts)
        {
            txt.UpdateFloatText(); 
        }
    }
    private void Start()
    {
        DontDestroyOnLoad(transform.parent.gameObject);
    }
    public void Show(string msg,int fontSize,Color color,Vector3 position ,Vector3 motion , float duration)
    {
        FloatingText floatingText1 = GetFloatingText();
        floatingText1.txt.text = msg;
        floatingText1.txt.fontSize = fontSize;
        floatingText1.txt.color = color;

        floatingText1.go.transform.position = Camera.main.WorldToScreenPoint(position);// convert ui canvas space position using player or normal movemnt
        floatingText1.motion = motion;
        floatingText1.duration = duration;

        floatingText1.Show();
    }
    private FloatingText GetFloatingText()
    {
        FloatingText txt = floatingTexts.Find(t => !t.active);//t is ennumerator
                                                              // this is same as for (int i=0;i<floatingtexts.count;i++)    { if(!floatigtexts[i].active)}
        if(txt == null)
        {
            txt = new FloatingText();
            txt.go = Instantiate(textPrefab);   
            txt.go.transform.SetParent(textContainer.transform);
            txt.txt = txt.go.GetComponent<Text>();

            floatingTexts.Add(txt); 
        }
        return txt;
    }

   
}
