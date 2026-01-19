using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using TMPro;

public class Respawn : MonoBehaviour
{
    GameObject prefab;
    float y;
    bool flying;
    int rotation;
    Score script;
    RotationScore script2;
    GameObject score_board;
    GameObject event_system;
    // Start is called before the first frame update
    void Start()
    {
        flying = false;
        rotation = 0;
        score_board = GameObject.Find("Score_score"); 
        script = score_board.GetComponent<Score>();
        event_system = GameObject.Find("EventSystem"); 
        script2 = event_system.GetComponent<RotationScore>();
    }

    // Update is called once per frame
    void Update()
    {
        y = transform.position.y;
        if(y < -1.2f)
        {
            script.score_property -= 1000;
            script2.Display(this.transform.position, "-1000");
            Destroy(this);
            prefab = Resources.Load<GameObject>("pancake");
            Instantiate(prefab, new Vector3(0.0f,0.8f,0.0f), Quaternion.identity);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Pan")
        {
            flying = false;
            if(rotation == 1)
            {
                script.score_property += 100;
                script2.Display(this.transform.position, "+100");
            }
            else if(rotation == 2)
            {
                script.score_property += 500;
                script2.Display(this.transform.position, "+500");
            }
            else if(rotation == 3)
            {
                script.score_property += 2000;
                script2.Display(this.transform.position, "+2000");
            }
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if(collision.gameObject.tag == "Pan")
        {
            flying = true;
            rotation = 0;
        }
    }

    void OnTriggerExit(Collider collision)
    {
        if((collision.gameObject.tag == "Pan") && flying == true)
        {
            rotation += 1;
        }
    }
}
