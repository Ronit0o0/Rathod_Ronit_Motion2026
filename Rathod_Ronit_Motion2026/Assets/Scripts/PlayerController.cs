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

    public float coyoteTime;

    public float groundCheckDistnace;

    public float offesetRayCast;
    public float coyoteTimer;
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
       
        Vector2 playerInput = new Vector2();

        if (Keyboard.current.rightArrowKey.isPressed)
        {
            playerInput.x += 1f;
        }
        if (Keyboard.current.leftArrowKey.isPressed)
        {
            playerInput.x -= 1f;
        }

        //If the player provides input for a jump, give them the initial jump velocity
        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            wasJumpTriggered = true;
        }

        MovementUpdate(playerInput);

        //Debug.Log(playerRB.linearVelocityX);

        //Debug.Log("Nothing Under My Feet");

        Vector2 groundednessChecker = new Vector2(0, -1);

        //Vector2 startPos = new Vector2(transform.position.x, transform.position.y - offesetRayCast);
        Debug.DrawRay(new Vector2(transform.position.x, transform.position.y - offesetRayCast), Vector2.down * groundCheckDistnace, Color.red);

    }

    private void MovementUpdate(Vector2 playerInput)
    {
        Vector2 newVelocity = playerRB.linearVelocity;
        if (playerInput.x != 0)
        {
            //accelerate
            newVelocity.x += playerInput.x * acceleration * Time.deltaTime;
        }
        else if (newVelocity.x > 0)
        {
            newVelocity += -newVelocity.normalized * acceleration * Time.deltaTime;
        }
        playerRB.linearVelocity = newVelocity;

        Vector2 currentVelocity = playerRB.linearVelocity;

        //Apply the gravity that we calculate over time
        currentVelocity.y += gravity * Time.deltaTime;

        if (wasJumpTriggered && IsGrounded())
        {
            //this will make the player jump by having the vector2 for the the velocity equal the jump velocity within the y axis
            currentVelocity.y = initialJumpVelocity;
        }
        wasJumpTriggered = false;

        playerRB.linearVelocity = currentVelocity;

        if (IsGrounded())
        {
            coyoteTimer = coyoteTime;
        }
        else
        {
            coyoteTimer -= Time.deltaTime;
        }

        if (wasJumpTriggered && coyoteTimer > 0)
        {
            Debug.Log("i can double jump");
            currentVelocity.y = initialJumpVelocity;
            coyoteTimer = 0;
        }
        wasJumpTriggered = false;
        if (currentVelocity.y < -terminalSpeed)
        {
            //Debug.Log("im being set to a cap speed");
            currentVelocity.y = -terminalSpeed;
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
        Vector2 startPos = new Vector2(transform.position.x, transform.position.y - offesetRayCast);
        RaycastHit2D onGround = Physics2D.Raycast(startPos, Vector2.down, groundCheckDistnace);

        if (!onGround)
        {
            //Debug.Log("I'm good");
            return false;
        }
        return true;
    }

    public FacingDirection GetFacingDirection()
    {
        if (playerRB.linearVelocityX > 0.1) 
        { 
            return FacingDirection.right;
        }        
        if (playerRB.linearVelocityX < -0.1)
        {
            return FacingDirection.left;
        }
            
        return FacingDirection.left;
    }
}
