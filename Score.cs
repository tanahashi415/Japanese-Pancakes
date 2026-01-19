using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Score : MonoBehaviour
{
    TextMeshProUGUI TextFrame;
    private int scoreB;
    private float scoreA;
    public bool isFinish;

    public float score_property
   {
     get { return scoreA; }
     set { scoreA = value; }
   }

   public int scoreB_property
   {
     get { return scoreB; }
     set { scoreB = value; }
   }
    // Start is called before the first frame update
    void Start()
    {
        TextFrame = GetComponent<TextMeshProUGUI>();
        scoreA = 0;
        isFinish = false;
    }

    // Update is called once per frame
    void Update()
    {
        if(isFinish == false)
        {
            scoreB = (int)scoreA;
            TextFrame.text = scoreB.ToString();
        }
    }
}
