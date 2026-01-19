using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// プレイヤー設定に関するスクリプト
public class Settings : MonoBehaviour
{
    public GameObject Slider_obj, X_obj, Y_obj;
    Slider MouseSlider;
    Toggle X, Y;
    public static float sensi;
    public static bool reverseX, reverseY;
    
    // Start is called before the first frame update
    void Start()
    {
        MouseSlider = Slider_obj.GetComponent<Slider>();
        X = X_obj.GetComponent<Toggle>();
        Y = Y_obj.GetComponent<Toggle>();
    }

    // Update is called once per frame
    void Update()
    {
        sensi = MouseSlider.value;
        reverseX = X.isOn;
        reverseY = Y.isOn;
    }

    // デフォルト設定に戻す
    public void Default()
    {
        MouseSlider.value = 2.0f;
        X.isOn = false;
        Y.isOn = false;
    }
}
