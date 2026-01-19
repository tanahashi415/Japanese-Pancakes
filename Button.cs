using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// タイトル画面の操作に関するスクリプト
public class Button : MonoBehaviour
{
    public GameObject FadeOutPanel; // フェードアウトパネル
    public GameObject FadeInPanel; // フェードインパネル
    public GameObject SettingPanel; // 設定画面
    public GameObject CreditPanel; // クレジット画面
    Image FadeOutAlpha; // フェードアウトパネルの画像
    Image FadeInAlpha; // フェードインパネルの画像
    bool isStart, isSettings, isCredit, first;
    float a, b;

    public AudioClip sound1;
    AudioSource audioSource;

    void Start()
    {
        Time.timeScale = 1.0f;
        FadeOutAlpha = FadeOutPanel.GetComponent<Image>();
        FadeInAlpha = FadeInPanel.GetComponent<Image>();
        isStart = false;
        isSettings = false;
        isCredit = false;
        first = true;
        FadeInPanel.SetActive(true);
        a = 0.0f;
        b = 1.0f;

        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        // フェードアウトしながらシーン遷移
        if (isStart == true)
        {
            a += Time.deltaTime;
            FadeOutAlpha.color = new Color(1, 1, 1, a);
            if (a > 1)
            {
                SceneManager.LoadScene("GameScene");
            }
        }

        // シーン読み込み時のフェードイン
        if (first == true)
        {
            b -= Time.deltaTime;
            FadeInAlpha.color = new Color(1, 1, 1, b);
            if (b < 0)
            {
                first = false;
                FadeInPanel.SetActive(false);
            }
        }
    }

    // ゲーム開始ボタン
    public void OnStart()
    {
        if (isStart == false)
        {
            isStart = true;
            audioSource.PlayOneShot(sound1);
            FadeOutPanel.SetActive(true);
        }
    }

    // 設定画面を開くボタン
    public void OnSettings()
    {
        if (isSettings == false)
        {
            isSettings = true;
            audioSource.PlayOneShot(sound1);
            SettingPanel.SetActive(true);
        }
    }

    // クレジット画面を開くボタン
    public void OnCredit()
    {
        if (isCredit == false)
        {
            isCredit = true;
            audioSource.PlayOneShot(sound1);
            CreditPanel.SetActive(true);
        }
    }

    // 設定画面を閉じるボタン
    public void BackSettings()
    {
        isSettings = false;
        audioSource.PlayOneShot(sound1);
        SettingPanel.SetActive(false);
    }

    // クレジット画面を閉じるボタン
    public void BackCredit()
    {
        isCredit = false;
        audioSource.PlayOneShot(sound1);
        CreditPanel.SetActive(false);
    }
}
