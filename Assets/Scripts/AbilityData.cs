using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AbilityData", menuName = "ScriptableObjects/AbilityData")]
public class AbilityData : ScriptableObject
{
    public string label; 
    [Range(0.1f, 4f)] public float castTime = 2f;
    //public ProjectileMove vfxPrefab;
    
    public List<AbilityEffect> effects;

    void OnEnable() {
        if (string.IsNullOrEmpty(label)) label = name;
        if (effects == null) effects = new List<AbilityEffect>();
    }
}







