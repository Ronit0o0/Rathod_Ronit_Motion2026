using UnityEngine;

public class PlayerVisuals : MonoBehaviour
{
    private Animator animator;
    public SpriteRenderer bodyRenderer;
    public PlayerControllerV2 playerController;

    private int isWalkingHash, isGroundedHash;

    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();

        isWalkingHash = Animator.StringToHash("IsWalking");
        isGroundedHash = Animator.StringToHash("IsGrounded");


    }

    // Update is called once per frame
    void Update()
    {
        VisualsUpdate();

    }

    public void ChangeAnimation(PlayerControllerV2.VisualState newState)
    {
        Debug.Log("Changing animation: " + newState.ToString());
        switch (newState)
        {
            case PlayerControllerV2.VisualState.idle:
                animator.Play("Idle");
                break;
            case PlayerControllerV2.VisualState.walk:
                animator.Play("Walking");
                break;
            case PlayerControllerV2.VisualState.jump:
                animator.Play("Jumping");
                break;
        }
    }


    //It is not recommended to make changes to the functionality of this code for the W10 journal.
    private void VisualsUpdate()
    {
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
