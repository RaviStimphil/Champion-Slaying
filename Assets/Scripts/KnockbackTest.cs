using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KnockbackTest : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D other){
        other.gameObject.GetComponent<Rigidbody2D>().AddForce(new Vector2(2500f, 0));
    }
}
