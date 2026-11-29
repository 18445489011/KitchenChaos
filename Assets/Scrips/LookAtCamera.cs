using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookAtCamera : MonoBehaviour
{

    // Update is called once per frame
    void Update()
    {
        transform.LookAt(Camera.main.transform);
        //这里教程在面对黄条方向与camera相反时采用的方法是代码解决，
        //但是我直接把黄条旋转180度让其在视觉上与camera一致，这样虽然不用写代码，
        //但是代码解决的方法更灵活，可以应对各种情况，而且可读性更强，这里仅为不写该代码的备注
    }
}
