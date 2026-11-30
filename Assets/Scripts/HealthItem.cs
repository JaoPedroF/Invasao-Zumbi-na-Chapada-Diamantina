using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public class HealthItem : MonoBehaviour, IITem
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int healthAmount = 1;
    public static event Action<int> OnHealthCollect;
    public void Collect()
    {
        OnHealthCollect?.Invoke(healthAmount);
        Destroy(gameObject);
    }


}
