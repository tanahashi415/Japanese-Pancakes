using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using unityroom.Api;

public class GameFinish : MonoBehaviour
{
    GameObject obj;
    Camera cam;
    Vector3 current_position, target_position;
    Quaternion current_rotation, target_rotation;
    public bool isFinish;
    float timer;

    GameObject TextFrame;
    TextMeshProUGUI Text;
    bool first, second, third;

    Score script;
    GameObject score_board;

    public GameObject TitleButton, RetryButton;
    // Start is called before the first frame update
    void Start()
    {
        obj = GameObject.Find("Main Camera");
        cam = obj.GetComponent<Camera>();
        current_position = new Vector3(0.0f, 1.5f, -1.8f);
        target_position = new Vector3(-5.15f, 3.56f, 7.6f);
        current_rotation = Quaternion.Euler(new Vector3(45f, 0f, 0f));
        target_rotation = Quaternion.Euler(new Vector3(0f, 10f, 0f));
        isFinish = false;
        timer = 0.0f;

        TextFrame = GameObject.Find("Comment");
        Text = TextFrame.GetComponent<TextMeshProUGUI>();
        first = false;
        second = false;
        third = false;

        score_board = GameObject.Find("Score_score"); 
        script = score_board.GetComponent<Score>();
    }

    // Update is called once per frame
    void Update()
    {
        if(isFinish == true)
        {
            timer += 0.01f;
            obj.transform.position = Vector3.Lerp(current_position, target_position, timer);
            obj.transform.rotation = Quaternion.Lerp(current_rotation, target_rotation, timer);
            cam.fieldOfView -= 0.33f;
        }

        if(timer >= 1)
        {
            isFinish = false;
            cam.fieldOfView = 27.0f;
            timer = 0.0f;
            first = true;
            Text.text = "・・・";
        }

        if(Input.GetMouseButtonDown(0) && (first == true))
        {
            first = false;
            Text.text = script.scoreB_property + "点だ";
            UnityroomApiClient.Instance.SendScore(1, script.scoreB_property, ScoreboardWriteMode.HighScoreDesc);
            second = true;
        }
        else if(Input.GetMouseButtonDown(0) && (second == true))
        {
            second = false;
            Text.text = "・・・";
            third = true;
        }
        else if(Input.GetMouseButtonDown(0) && (third == true))
        {
            third = false;
            if(script.scoreB_property < -10000)
            {
                Text.text = "ぶち〇すぞ";
            }
            else if((script.scoreB_property >= -10000) && (script.scoreB_property < 2000))
            {
                Text.text = "やり直しだ";
            }
            else if((script.scoreB_property >= 2000) && (script.scoreB_property < 8000))
            {
                Text.text = "まずまずの出来だな";
            }
            else if(script.scoreB_property >= 8000)
            {
                Text.text = "いいじゃないか\n最高の出来だ";
            }
            TitleButton.SetActive(true);
            RetryButton.SetActive(true);
        }
    }
}
