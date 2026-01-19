using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class RotationScore : MonoBehaviour
{
    GameObject cam;
    public GameObject panel;
    public TextMeshProUGUI Text;
    Vector3 direction;
    RectTransform RectTransform_get;
    // Start is called before the first frame update
    void Start()
    {
        cam = GameObject.Find("Main Camera");
        RectTransform_get = panel.GetComponent<RectTransform>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Display(Vector3 pos, string point)
    {
        panel.SetActive(true);
        Text.text = point;
        RectTransform_get.position = pos; 
        RectTransform_get.LookAt(cam.transform.position);
        StartCoroutine("Wait");
    }

    IEnumerator Wait()
    {
        yield return new WaitForSeconds(1f);
        panel.SetActive(false);
    }
}
