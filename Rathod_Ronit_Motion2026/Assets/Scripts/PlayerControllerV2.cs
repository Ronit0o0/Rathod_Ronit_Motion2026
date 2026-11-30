using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class PlayerControllerV2 : MonoBehaviour
{
    public enum FacingDirection
    {
        left, right
    }

    public enum MoveState
    {
        idle, move, walk, jump
    }
    private MoveState currentMoveState = MoveState.idle;

    private bool isDashing = false;

    public float dashSpeed;

    public float dashDuration;

    private bool dashTriggered = false;

    public Rigidbody2D playerRB;

    public float accelerationTime;
    public float decelerationTime;
    public float maxSpeed;

    public float groundCheckDistance;

    public LayerMask groundMask;

    private float timeDashing = 0;  

    private float acceleration;
    private float deceleration;

    //This is storing the last direction that the character has been facing
    private FacingDirection lastFacingDirection = FacingDirection.right;
    private Vector2 playerInput;

    // Start is called before the first frame update
    void Start()
    {
        acceleration = maxSpeed / accelerationTime;
        deceleration = maxSpeed / decelerationTime;
    }

    void FixedUpdate()
    {
        //The input from the player needs to be determined and then passed in the to the MovementUpdate which should
        //manage the actual movement of the character.
        playerInput = new Vector2();
        if (Keyboard.current.leftArrowKey.isPressed)
        {
            playerInput.x -= 1f;
        }
        if (Keyboard.current.rightArrowKey.isPressed)
        {
            playerInput.x += 1f;
        }

        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
        {

        }

        MovementUpdate(playerInput);
    }



    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.leftShiftKey.wasPressedThisFrame)
        {
            dashTriggered = true;
            isDashing = true;
        }
    }

    private void MovementUpdate(Vector2 playerInput)
    {
        Vector2 currentVelocity = playerRB.linearVelocity;

        if(!isDashing)
        {
            currentVelocity = WalkUpdate(playerInput, currentVelocity);
        }
        else
        {
            if(dashTriggered)
            {
                if(lastFacingDirection == FacingDirection.left)
                {
                    currentVelocity.x = -dashSpeed;
                }
                else if (lastFacingDirection == FacingDirection.right)
                {
                    currentVelocity.x = dashSpeed;
                }
                dashTriggered = false;  
            }
            timeDashing += Time.deltaTime;
            if(timeDashing > dashDuration)
            {
                isDashing = false;
                timeDashing = 0f;
            }

        }


        //If we are not dashing, then apply input related stuff as normal (for horizontal motion)
        currentVelocity = WalkUpdate(playerInput, currentVelocity);

        playerRB.linearVelocity = currentVelocity;
    }

    private Vector2 WalkUpdate(Vector2 playerInput, Vector2 currentVelocity)
    {
        if (playerInput.x != 0)
        {
            currentVelocity.x += playerInput.x * acceleration * Time.deltaTime;
        }
        else
        {
            //Player is not pressing keys, so we are decelerating
            float changeInXVelocity = Mathf.Sign(currentVelocity.x) * deceleration * Time.deltaTime;

            //If the change would make the velocity switch directions, then stop
            if (Mathf.Abs(changeInXVelocity) > Mathf.Abs(currentVelocity.x))
            {
                currentVelocity.x = 0f;
            }
            //Else, decelerate as normal
            else
            {
                currentVelocity.x -= changeInXVelocity;
            }
        }

        if (Mathf.Abs(currentVelocity.x) > maxSpeed)
        {
            currentVelocity.x = maxSpeed * Mathf.Sign(currentVelocity.x);

            //Mathf.Clamp(-maxSpeed, maxSpeed, );
        }

        return currentVelocity;
    }

    public bool IsWalking()
    {
        return playerRB.linearVelocity.x != 0;
    }
    public bool IsGrounded()
    {
        //THE ORDER OF THE PARAMETERS MATTERS!!!
        bool isGrounded = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistance, groundMask);
        //Debug.DrawLine(transform.position, transform.position + Vector3.down * groundCheckDistance, Color.red);
        return isGrounded;
    }

    public FacingDirection GetFacingDirection()
    {
        if (playerRB.linearVelocityX > 0)
        {
            lastFacingDirection = FacingDirection.right;
        }
        else if (playerRB.linearVelocityX < 0)
        {
            lastFacingDirection = FacingDirection.left;
        }

        return lastFacingDirection;
    }
}