using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cook : MonoBehaviour
{
    Material m_Material;
    Color m_Color;
    float r, g, b, a, t;
    Score script;
    GameObject score_board;
    
    // Start is called before the first frame update
    void Start()
    {
        m_Material = GetComponent<Renderer>().material;
        m_Material.color = new Color32(255, 182, 0, 0);
        r = m_Material.color.r;
        g = m_Material.color.g;
        b = m_Material.color.b;
        a = 0.0f;
        t = 0.0f;
        score_board = GameObject.Find("Score_score"); 
        script = score_board.GetComponent<Score>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnTriggerStay(Collider collision)
    {
        if(collision.gameObject.tag == "Pan")
        {
            if(a < 1)
            {
                a += 0.066f * Time.deltaTime;
                m_Material.color = new Color(r, g, b, a);
                script.score_property += 150f * Time.deltaTime;
            }
            else
            {
                t += Time.deltaTime;
                m_Material.color = Color.Lerp(new Color(r, g, b, a), Color.black, 0.066f * t);
                script.score_property -= 300f * Time.deltaTime;
            }
        }
    }
}
