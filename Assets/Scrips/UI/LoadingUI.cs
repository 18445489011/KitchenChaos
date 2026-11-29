using System.Collections;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine;
using TMPro;



public class LoadingUI : MonoBehaviour
{
    private void Start()
    {
        StartCoroutine(DotAnimation());
    }
    [SerializeField]private TextMeshProUGUI dotText;
    IEnumerator DotAnimation()
    {
        while(true)
        {
            dotText.text = ".";
            yield return new WaitForSeconds(0.5f);
            dotText.text = "..";
            yield return new WaitForSeconds(0.45f);
            dotText.text = "...";
            yield return new WaitForSeconds(0.4f);
            dotText.text = "....";
            yield return new WaitForSeconds(0.4f);
            dotText.text = ".....";
            yield return new WaitForSeconds(0.35f);
            dotText.text = "......";
            yield return new WaitForSeconds(0.3f);
        }
    }
}
