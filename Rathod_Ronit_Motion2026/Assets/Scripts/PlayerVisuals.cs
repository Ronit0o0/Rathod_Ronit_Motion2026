using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This script manages updating the visuals of the character based on the values that are passed to it from the PlayerController.
/// NOTE: You shouldn't make changes to this script when attempting to implement the functionality for the W10 journal.
/// </summary>
public class PlayerVisuals : MonoBehaviour
{
    private Animator animator;
    public SpriteRenderer bodyRenderer;
    public PlayerControllerV2 playerController;

    private int isWalkingHash, isGroundedHash;

    // Start is called before the first frame update
    void Start()
    {
        isWalkingHash = Animator.StringToHash("IsWalking");
        isGroundedHash = Animator.StringToHash("IsGrounded");

        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        VisualsUpdate();
    }

    //It is not recommended to make changes to the functionality of this code for the W10 journal.
    private void VisualsUpdate()
    {
        //This only changes when I press left and right
        animator.SetBool(isWalkingHash, playerController.IsWalking());

        //This only changes when I am on the ground or in the air
        animator.SetBool(isGroundedHash, playerController.IsGrounded());

        switch (playerController.GetFacingDirection())
        {
            case PlayerControllerV2.FacingDirection.left:
                bodyRenderer.flipX = true;
                break;
            case PlayerControllerV2.FacingDirection.right:
            default:
                bodyRenderer.flipX = false;
                break;
        }
    }
}
