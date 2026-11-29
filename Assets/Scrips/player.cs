using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class player : KitchenObjectHolder
{
    public static player Instance {get;private set;}
    [SerializeField]private float moveSpeed=7;//定义主角的速度
    [SerializeField]float rotateSpeed = 10;//定义主角（视角）旋转速度
    [SerializeField]private GameInput gameInput;
    [SerializeField]private LayerMask counterLayerMask;//定义柜台的LayerMaskd
    private bool isWalking =false;
    private BaseCounter selectedcounter;
    [SerializeField]private ParticleSystem dustParticleSystem;//走路脚下的灰尘特效（留空会自动在子物体里找）
    private Rigidbody rb;//刚体引用（加了刚体后移动必须交给物理引擎，否则残留速度会在角落作怪）
    private void Awake()
    {
        Instance = this;
        rb = GetComponent<Rigidbody>();
        if(rb != null)
        {
            rb.freezeRotation = true;//物理引擎不许碰人物旋转，朝向全权由代码控制（防止撞墙后被推着自转）
        }
    }
    private void Start()
    {
        gameInput.OnInteractAction += GameInput_OnInteractAction;
        gameInput.OnOperateAction += GameInput_OnOperateAction;
        if(dustParticleSystem == null)//没有手动赋值时先在子物体里找（true=包含未激活的物体）
        {
            dustParticleSystem = GetComponentInChildren<ParticleSystem>(true);
        }
        if(dustParticleSystem == null)//子物体里也没有：全场景按名字找（防止它被拖出 player）
        {
            GameObject dustGo = GameObject.Find("PlayerMovingParticles");
            if(dustGo != null)
            {
                dustParticleSystem = dustGo.GetComponent<ParticleSystem>();
                dustGo.transform.SetParent(transform, false);//收养：挂回 player 身下，让灰尘跟着人走
            }
        }
        if(dustParticleSystem != null)
        {
            dustParticleSystem.Stop(true, ParticleSystemStopBehavior.StopEmitting);//开局未移动，先停掉（PlayOnAwake=1 会自动播）
        }
        else//找不到就只报一次，别每帧崩
        {
            string names = "";
            for(int i = 0; i < transform.childCount; i++)
            {
                names += transform.GetChild(i).name + " / ";
            }
            Debug.LogWarning("player 下没找到 ParticleSystem，子物体有: " + names);
        }
    }
    private void Update()
    {
        HandleInteraction();
    }
    // Start is called before the first frame update
    // void Start()
    // {
        
    // }

    // Update is called once per frame
    // void Update()
    // {
    //     Vector3 direction =gameInput.GetMovementDirectionNormalized();
    //     isWalking = direction != Vector3.zero;
    //     transform.position += direction *Time.deltaTime*moveSpeed;
    //     if(direction!=Vector3.zero)//主角在移动后的朝向
    //     {
    //         transform.forward = Vector3.Slerp(transform.forward,direction,Time.deltaTime*rotateSpeed);
    //         //原式：transform.forward = direction;保持主角前方向与移动方向一致，现式子加入了Slerp函数来控制主角在旋转视角时平滑的转向而不突兀，其次注意Vector3中Lerp和Slerp的不同
            
        
    //     }
    // }
    //为何不用该函数而是把该函数移交至FixedUpdate？
    //答：因为该函数与unity中刚体效果频率不同，会出现人物闪烁现象，所以改用下面的
    private void FixedUpdate()
    {
         HandleMovement();
        
    }
    public bool IsWalking
    {
        get{
            return isWalking;
        }
    }
    private void GameInput_OnInteractAction(object sender, System.EventArgs e)
    {
        //HandleInteraction();
        selectedcounter?.Interact(this);
    }
    private void GameInput_OnOperateAction(object sender, System.EventArgs e)
    {
        selectedcounter?.InteractOperate(this);
    }
    private void HandleMovement()
    {
        Vector3 direction =gameInput.GetMovementDirectionNormalized();
        isWalking = direction != Vector3.zero;
        HandleWalkingParticles();//走路时喷灰尘，停下时停止发射
        if(rb != null)
        {
            rb.velocity = direction * moveSpeed;//用刚体速度移动：有输入给速度，没输入速度清零，撞墙不会残留速度
        }
        else
        {
            transform.position += direction *Time.deltaTime*moveSpeed;//没挂刚体时的兜底（旧行为）
        }
        if(direction!=Vector3.zero)//主角在移动后的朝向
        {
            transform.forward = Vector3.Slerp(transform.forward,direction,Time.deltaTime*rotateSpeed);
            //原式：transform.forward = direction;保持主角前方向与移动方向一致，现式子加入了Slerp函数来控制主角在旋转视角时平滑的转向而不突兀，其次注意Vector3中Lerp和Slerp的不同
            
        
        }
    }
    private void HandleWalkingParticles()
    {
        if(dustParticleSystem == null)return;//没粒子就直接跳过，避免每帧空引用
        if(isWalking && !dustParticleSystem.isEmitting)//开始走路：确保在播
        {
            dustParticleSystem.Play(true);
        }
        else if(!isWalking && dustParticleSystem.isEmitting)//停下：不再发新粒子，让已喷出的自然消散
        {
            dustParticleSystem.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }
    private void HandleInteraction()
    {

        // RaycastHit hitinfo;
        if(Physics.Raycast(transform.position,transform.forward,out RaycastHit hitinfo,2f,counterLayerMask))//判断前方是否有障碍物
        {
            if(hitinfo.transform.TryGetComponent<BaseCounter>(out BaseCounter counter))//判断前方是否为柜台
            {
                //counter.Interact();
                SetSelectedCounter(counter);
            }
            else
            {
                SetSelectedCounter(null);
            }
            // print(hitinfo.collider.gameObject);

        }
        else
        {
            SetSelectedCounter(null);
        }
        
    }
    public void SetSelectedCounter(BaseCounter counter)
    {
        if(counter!=selectedcounter)
        {
            selectedcounter?.CancelSelect();
            counter?.SelectCounter();
        }
        this.selectedcounter=counter;
    }
}
