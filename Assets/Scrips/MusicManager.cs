using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class MusicManager : MonoBehaviour
{
    private const string VOLUME_KEY2 = "MusicVolumeKey";
    public static MusicManager Instance{get;private set;}
    private AudioSource audioSource;
    private float originalVolume;
    private int volume = 5;
    //用户可调整的音量大小，从0-10
    private void Awake()
    {
        Instance = this;
        LoadVolume();
    }
    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        originalVolume = audioSource.volume;
        
        UpdateVolume();
    }
    private void UpdateVolume()
    {
    if(volume == 0) 
    {
        audioSource.mute = true;
    }
    else
    {
        audioSource.mute = false;
        audioSource.volume = originalVolume * (volume/10f);
    }
    if(!audioSource.isPlaying)
    {
        audioSource.Play();
    }
    }
    public void ChangeVolume()
    {
        volume++;
        if(volume > 10) volume = 0;
        SaveVolume();
        UpdateVolume();
    }
    public int GetVolume()
    {
        return volume;
    }
    private void SaveVolume()
    {
        PlayerPrefs.SetInt(VOLUME_KEY2,volume);
    }
    private void LoadVolume()
    {
        volume = PlayerPrefs.GetInt(VOLUME_KEY2,volume);
    }
}
