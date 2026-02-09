using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "KnockbackEffect", menuName = "ScriptableObjects/AbilityEffects/Knockback")]
public class KnockbackEffect : AbilityEffect {
    public float force;

    public override void Execute(GameObject caster, GameObject target) {
        var dir = (target.transform.position - caster.transform.position).normalized;
        target.GetComponent<Rigidbody>().AddForce(dir * force, ForceMode.Impulse);
        Debug.Log($"{caster.name} knocked back {target.name} with force {force}");
    }
}
