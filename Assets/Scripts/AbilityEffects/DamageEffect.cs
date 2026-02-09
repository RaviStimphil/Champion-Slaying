using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DamageEffect", menuName = "ScriptableObjects/AbilityEffects/DamageEffect")]
public class DamageEffect : AbilityEffect {
    public int amount;
    public ElementType element = ElementType.Normal;
    public DamageProperty[] properties = {DamageProperty.SkillHit};
    public override void Execute(GameObject caster, GameObject target) {
        //target.GetComponent<Health>().ApplyDamage(amount);
        Debug.Log($"{caster.name} dealt {amount} damage to {target.name}");
    }
}
