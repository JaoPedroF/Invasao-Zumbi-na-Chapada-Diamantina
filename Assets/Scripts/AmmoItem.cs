using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public class AmmoItem : MonoBehaviour, IITem
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int ammoAmount = 30;
    public static event Action<int> OnAmmoCollect;
    public void Collect()
    {
        OnAmmoCollect?.Invoke(ammoAmount);
        Destroy(gameObject);
    }
}
