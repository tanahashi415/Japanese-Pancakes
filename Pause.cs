using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Pause : MonoBehaviour
{
    public GameObject PausePannel;
    public GameObject FadeOutPanel;
    Image FadeAlpha;
    bool isPause, isGo, isRetry;
    float a;

    public AudioClip sound1;
    AudioSource audioSource;

    // Start is called before the first frame update
    void Start()
    {
        FadeAlpha = FadeOutPanel.GetComponent<Image>();
        isPause = false;
        isGo = false;
        isRetry = false;
        a = 0.0f;

        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape) && (isPause == false))
        {
            Time.timeScale = 0.0f;
            isPause = true;
            PausePannel.SetActive(true);
        }
        else if(Input.GetKeyDown(KeyCode.Escape) && (isPause == true))
        {
            isPause = false;
            PausePannel.SetActive(false);
            Time.timeScale = 1.0f;
        }

        if(isGo == true)
        {
            a += 0.01f;
            FadeAlpha.color = new Color(1, 1, 1, a);
            if(a > 1)
            {
                SceneManager.LoadScene("Title");
            }
        }

        if(isRetry == true)
        {
            a += 0.01f;
            FadeAlpha.color = new Color(1, 1, 1, a);
            if(a > 1)
            {
                SceneManager.LoadScene("GameScene");
            }
        }
    }

    public void GoTitle()
    {
        if(isGo == false)
        {
            isGo = true;
            audioSource.PlayOneShot(sound1);
            FadeOutPanel.SetActive(true);
        }
    }

    public void Retry()
    {
        if(isRetry == false)
        {
            isRetry = true;
            audioSource.PlayOneShot(sound1);
            FadeOutPanel.SetActive(true);
        }
    }
}
