using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameStart : MonoBehaviour
{
    GameObject obj;
    Camera cam;
    Vector3 current_position, target_position;
    Quaternion current_rotation, target_rotation;
    bool ispush, ismove;
    float timer;

    public GameObject FadeInPanel;
    Image FadeAlpha;
    bool isStart;
    float a;

    TimeLimit script;
    GameObject TimeManager;

    GameObject TextFrame;
    TextMeshProUGUI Text;
    bool first, second, third, fourth, fifth, sixth, seventh;
    // Start is called before the first frame update
    void Start()
    {
        Time.timeScale = 0.0f;
        obj = GameObject.Find("Main Camera");
        cam = obj.GetComponent<Camera>();
        current_position = obj.transform.position;
        target_position = new Vector3(0.0f, 1.5f, -1.8f);
        current_rotation = obj.transform.rotation;
        target_rotation = Quaternion.Euler(new Vector3(45f, 0f, 0f));
        ispush = true;
        ismove = false;
        timer = 0.0f;

        FadeInPanel.SetActive(true);
        FadeAlpha = FadeInPanel.GetComponent<Image>();
        isStart = true;
        a = 1.0f;

        TimeManager = GameObject.Find("Time_time"); 
        script = TimeManager.GetComponent<TimeLimit>();

        TextFrame = GameObject.Find("Comment");
        Text = TextFrame.GetComponent<TextMeshProUGUI>();
        Text.text = "真夏の日本で\nパンケーキは焼ける？";
        first = true;
        second = false;
        third = false;
        fourth = false;
        fifth = false;
        sixth = false;
        seventh = false;
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetMouseButtonDown(0) && (first == true))
        {
            first = false;
            Text.text = "・・・";
            second = true;
        }
        else if(Input.GetMouseButtonDown(0) && (second == true))
        {
            second = false;
            Text.text = "パンケーキを\n一つ頼む";
            third = true;
        }
        else if(Input.GetMouseButtonDown(0) && (third == true))
        {
            third = false;
            Text.text = "両面焼きで";
            fourth = true;
        }
        else if(Input.GetMouseButtonDown(0) && (fourth == true))
        {
            fourth = false;
            Text.text = "いつも通り";
            fifth = true;
        }
        else if(Input.GetMouseButtonDown(0) && (fifth == true))
        {
            fifth = false;
            Text.text = "焦がさないように\n何度もひっくり返すんだ";
            sixth = true;
        }
        else if(Input.GetMouseButtonDown(0) && (sixth == true))
        {
            sixth = false;
            Text.text = "最高の一枚を\n頼むよ";
            seventh = true;
        }
        else if(Input.GetMouseButtonDown(0) && (seventh == true))
        {
            seventh = false;
            ispush = false;
        }
        if(Input.GetMouseButtonDown(0) && (ispush == false))
        {
            ispush = true;
            ismove = true;
        }

        if(ismove == true)
        {
            timer += 0.01f;
            obj.transform.position = Vector3.Lerp(current_position, target_position, timer);
            obj.transform.rotation = Quaternion.Lerp(current_rotation, target_rotation, timer);
            cam.fieldOfView += 0.33f;
        }

        if(timer >= 1)
        {
            ismove = false;
            cam.fieldOfView = 60.0f;
            Time.timeScale = 1.0f;
            script.enabled = true;
            timer = 0.0f;
        }

        if(isStart == true)
        {
            a -= 0.01f;
            FadeAlpha.color = new Color(1, 1, 1, a);
            if(a < 0)
            {
                isStart = false;
                FadeInPanel.SetActive(false);
            }
        }
    }
}
