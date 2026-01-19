using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using TMPro;

public class TimeLimit : MonoBehaviour
{
    public GameObject screen;
    GameObject obj, obj2;
    GameFinish script;
    Score script2;
    TextMeshProUGUI TextFrame;
    Material sky;
    private float time, limited_time;
    bool isPlay;

    GameObject light_obj;
    Light lt;

    // Start is called before the first frame update
    void Start()
    {
        obj = GameObject.Find("FinishManager");
        script = obj.GetComponent<GameFinish>();
        obj2 = GameObject.Find("Score_score");
        script2 = obj2.GetComponent<Score>();
        TextFrame = GetComponent<TextMeshProUGUI>();
        sky = Resources.Load<Material>("FS003_Sunset_Cubemap");
        time = 0.0f;
        limited_time = 60.0f;
        isPlay = true;

        light_obj = GameObject.Find("Directional Light");
        lt = light_obj.GetComponent<Light>();
    }

    // Update is called once per frame
    void Update()
    {
        if(isPlay == true)
        {
            time += Time.deltaTime;
            limited_time = 60.0f - time;
            TextFrame.text = limited_time.ToString("00.00");

            lt.color = Color.Lerp(new Color32(255, 244, 214, 255), new Color32(255, 188, 138, 255), time / 60.0f);
        }

        if((limited_time <= 0.0f) && (isPlay == true))
        {
            isPlay = false;
            script2.isFinish = true;
            TextFrame.text = 0.0f.ToString("00.00");
            screen.SetActive(true);
            RenderSettings.skybox = sky;
            StartCoroutine("Wait");
        }
    }

    IEnumerator Wait()
    {
        yield return new WaitForSeconds(1f);
        script.isFinish = true;
        Time.timeScale = 0.0f;
        screen.SetActive(false);
    }
}
