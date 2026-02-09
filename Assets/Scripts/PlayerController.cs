using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.InputSystem;
using UnityEngine;


public class PlayerController : MonoBehaviour
{
    public Vector2 moveInput;
    public Rigidbody2D rb; 
    public float moveSpeed;

    public AbilityData skillOne; 
    public GameObject target; 
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void FixedUpdate(){
        if(moveInput != Vector2.zero){
            rb.AddForce(moveInput * moveSpeed * Time.deltaTime);
        }
    }

    public void OnMovement(InputValue value){
        
        moveInput = value.Get<Vector2>();
        
        
    }
    public void OnAbility1(){
        foreach(AbilityEffect effect in skillOne.effects){
            effect.Execute(gameObject, target);
        }
    }
}
