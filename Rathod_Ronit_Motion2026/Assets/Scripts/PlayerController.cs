using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public Rigidbody2D playerRB;

    public float maxSpeed;

    public float accelerationTime;
    private float acceleration;

    public float apexHeight;
    public float apexTime;

    private bool wasJumpTriggered;

    float gravity;
    float initialJumpVelocity;

    public float terminalSpeed;

    Vector3 currentVelocity;

    public enum FacingDirection
    {
        left, right
    }

    // Start is called before the first frame update
    void Start()
    {
        gravity = -2 * apexHeight / (apexTime * apexTime);
        initialJumpVelocity = 2 * apexHeight / apexTime;

        acceleration = maxSpeed / accelerationTime;
    }

    void FixedUpdate()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        //If the player provides input for a jump, give them the initial jump velocity
        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            wasJumpTriggered = true;
        }

        Vector2 playerInput = new Vector2();

        if (Keyboard.current.rightArrowKey.isPressed)
        {
            playerInput.x += 1f;
        }
        if (Keyboard.current.leftArrowKey.isPressed)
        {
            playerInput.x -= 1f;
        }

        MovementUpdate(playerInput);

        //Debug.Log(playerRB.linearVelocityX);

        //Debug.Log("Nothing Under My Feet");

        Debug.DrawRay(transform.position, -Vector2.up, Color.red);
        
       

        
    }

    private void MovementUpdate(Vector2 playerInput)
    {
        Vector2 newVelocity = playerRB.linearVelocity;
        if (playerInput.x != 0)
        {
            //accelerate
            newVelocity += playerInput * acceleration * Time.deltaTime;
        }
        else
        {
            newVelocity += -newVelocity.normalized * acceleration * Time.deltaTime;
        }
        playerRB.linearVelocity = newVelocity;

        Vector2 currentVelocity = playerRB.linearVelocity;

        //Apply the gravity that we calculate over time
        currentVelocity.y += gravity * Time.deltaTime;

        if (wasJumpTriggered)
        {
            //this will make the player jump by having the vector2 for the the velocity equal the jump velocity within the y axis
            currentVelocity.y = initialJumpVelocity;
            wasJumpTriggered = false;
        }

        if (currentVelocity.y < -terminalSpeed)
        {
            currentVelocity.y = -terminalSpeed;
            Debug.Log("im being set to a cap speed");
        }

        playerRB.linearVelocity = currentVelocity;
        
    }

    public bool IsWalking()
    {
        if (playerRB.linearVelocityX !> 0.5 || playerRB.linearVelocityX! < -0.5)
        {
            return true;
        }
        return false;
        
    }
    public bool IsGrounded()
    {
        RaycastHit2D onGround = Physics2D.Raycast(transform.position, -Vector2.up, transform.position.y + 2f);

        if (!onGround)
        {
            Debug.Log("I'm good");
            return false;
        }
        return true;
    }

    public FacingDirection GetFacingDirection()
    {
        if (playerRB.linearVelocityX! > 0.1) 
        { 
            return FacingDirection.right;
        }        
        if (playerRB.linearVelocityX! < -0.1)
        {
            return FacingDirection.left;
        }
            
        return FacingDirection.left;
    }
}
