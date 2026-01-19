using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Move : MonoBehaviour
{
    float _sensi;
    int _reverseX, _reverseY;
    // Start is called before the first frame update
    void Start()
    {
        _sensi = Settings.sensi;
        if(Settings.reverseX == true)
        {
            _reverseX = -1;
        }
        else if(Settings.reverseX == false)
        {
            _reverseX = 1;
        }

        if(Settings.reverseY == true)
        {
            _reverseY = -1;
        }
        else if(Settings.reverseY == false)
        {
            _reverseY = 1;
        }
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 rotation = transform.localEulerAngles;
        float rotX = Input.GetAxis("Mouse X");
        float rotY = Input.GetAxis("Mouse Y");
        rotation.x += -rotY * Time.deltaTime * 100 * _sensi * _reverseY;
        rotation.z += rotX * Time.deltaTime * 100 * _sensi * _reverseX;
        transform.localEulerAngles = rotation;
    }
}
