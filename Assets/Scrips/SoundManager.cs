using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;//EventArgs/EventHandler 在这里
using Random = UnityEngine.Random;//用了System后Random有歧义，明确指定Unity的Random

public class SoundManager : MonoBehaviour
{
    private const string VOLUME_KEY = "SoundVolumeKey";
    public static SoundManager Instance{get;private set;}
    public event EventHandler OnVolumeChanged;//音效总音量变化事件：煎台等本地AudioSource靠它实时同步音量
    [SerializeField]private AudioClipRefsSO audioClipRefsSO;
    private float volume = 5f;
    private void Awake()
    {
        Instance = this;
        LoadVolume();
    }
    private void Start()
    {
       OrderManager.Instance.OnRecipeSuccessed += OrderManager_OnRecipeSuccessed;
       OrderManager.Instance.OnRecipeFailed += OrderManager_OnRecipeFailed;
       CuttingCounter.OnCut += CuttingCounter_OnCut;
       KitchenObjectHolder.OnDrop += KitchenObjectHolder_OnDrop;
       KitchenObjectHolder.OnPickup += KitchenObjectHolder_OnPickUp;
       TrashCounter.OnObjectTrashed += TrashCounter_OnObjectTrashed;
    }
    private void OnDestroy()
    {
        // 退订，避免场景重载后已销毁的 SoundManager 仍被调用
        if(OrderManager.Instance != null)
        {
            OrderManager.Instance.OnRecipeSuccessed -= OrderManager_OnRecipeSuccessed;
            OrderManager.Instance.OnRecipeFailed -= OrderManager_OnRecipeFailed;
        }
        CuttingCounter.OnCut -= CuttingCounter_OnCut;
        KitchenObjectHolder.OnDrop -= KitchenObjectHolder_OnDrop;
        KitchenObjectHolder.OnPickup -= KitchenObjectHolder_OnPickUp;
        TrashCounter.OnObjectTrashed -= TrashCounter_OnObjectTrashed;

        
    }
    public void TrashCounter_OnObjectTrashed(object sender,System.EventArgs e)
    {
        PlaySound(audioClipRefsSO.trash);
    }
    public void KitchenObjectHolder_OnPickUp(object sender,System.EventArgs e)
    {
        PlaySound(audioClipRefsSO.objectPickup);
    }
    public void KitchenObjectHolder_OnDrop(object sender,System.EventArgs e)
    {
        PlaySound(audioClipRefsSO.objectDrop);
    }

    public void CuttingCounter_OnCut(object sender,System.EventArgs e)
    {
        PlaySound(audioClipRefsSO.chop);
    }
     public void OrderManager_OnRecipeSuccessed(object sender,System.EventArgs e)
    {
        PlaySound(audioClipRefsSO.deliverSuccess);
    }
    public void OrderManager_OnRecipeFailed(object sender,System.EventArgs e)
    {
        PlaySound(audioClipRefsSO.deliverFail);
    }
    public void PlayCountDownSound()
    {
        PlaySound(audioClipRefsSO.warning);
    }
    public void PlaySound(float volumeMutipler = .1f)
    {
        PlaySound(audioClipRefsSO.footstep,volumeMutipler);//不能乘volume：底层PlaySound里还会再乘一次volume/10，乘两次音量会变成平方
    }

    private void PlaySound(AudioClip[] clips,float volumeMutipler = .1f)
    {
        PlaySound(clips,Camera.main.transform.position,volumeMutipler);
    }

    private void PlaySound(AudioClip[] clips,Vector3 position,float volumeMutipler = .1f)
    {
        if(volume == 0) return;
        int index = Random.Range(0,clips.Length);
        AudioSource.PlayClipAtPoint(clips[index],position,volumeMutipler * (volume / 10.0f));
    }
    public void PlayStepSound()
    {
        PlaySound(audioClipRefsSO.footstep);
    }
    public void ChangeVolume()
    {
        //用户设置中音量及音效的改变范围为1-10，但代码中为0-1，
        // 所以volume = volume / 10;
        volume++;
        if(volume > 10)
        {
            volume = 0;
        }
        SaveVolume();
        OnVolumeChanged?.Invoke(this,EventArgs.Empty);//广播音量变化，让煎台这类本地AudioSource实时跟上

    }
    public int GetVolume()
    {
        return (int)volume;
    }
    public float GetVolumeNormalized()//供本地AudioSource换算：0~10的音量换算成0~1
    {
        return volume / 10.0f;
    }
    private void SaveVolume()
    {
        PlayerPrefs.SetInt(VOLUME_KEY,(int)volume);
    }
    private void LoadVolume()
    {
        volume = PlayerPrefs.GetInt(VOLUME_KEY,(int)volume);
    }
    public void PlayWarningSound()
    {
        PlaySound(audioClipRefsSO.warning);
    }
}
