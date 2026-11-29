using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClearStaticDate : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        TrashCounter.ClearStaticData();
        KitchenObjectHolder.ClearStaticData();
        CuttingCounter.ClearStaticData();
    }

}
