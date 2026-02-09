using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public abstract class AbilityEffect : ScriptableObject {
    public abstract void Execute(GameObject caster, GameObject target);
}
