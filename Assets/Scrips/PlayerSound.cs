using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSound : MonoBehaviour
{
    private player playering;
    private float stepSoundRate = .2f;
    private float stepSoundTimer = 0;
    // Start is called before the first frame update
    void Start()
    {
        playering = GetComponent<player>();
    }

    // Update is called once per frame
    void Update()
    {
       if(playering.IsWalking)
       {     
        stepSoundTimer +=Time.deltaTime;
        if(stepSoundTimer >= stepSoundRate)
        {
            stepSoundTimer = 0;
            SoundManager.Instance.PlayStepSound();
        }
     } 
    }
}
