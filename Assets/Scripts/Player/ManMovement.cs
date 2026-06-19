using UnityEngine;

public class ManMovement : MonoBehaviour
{
  private Rigidbody2D body;
  [SerializeField] private float speed = 6f;
  [SerializeField] private float force = 6f;
  [SerializeField] private LayerMask groundLayer;
  [SerializeField] private LayerMask wallLayer;
  [SerializeField] private float jumpSpeed = 4f;
  [SerializeField] private AudioClip jump;
  private BoxCollider2D boxCollider2D;
  private Transform transForm;
  private int maxJump = 2;
  private int jumpRemaining;
  private Animator animator;
  private float horizontalInput;
  private ManInput manInput;
  private PlayerInput inputActions;
  private float currentSpeed;
  private Vector2 horizontalMovement;

    private void Awake() {
    body = GetComponent<Rigidbody2D>();
    animator = GetComponent<Animator>();
    boxCollider2D = GetComponent<BoxCollider2D>();
    transForm = GetComponent<Transform>();
    jumpRemaining = maxJump;
    manInput = GetComponent<ManInput>();
    inputActions = new PlayerInput();
    inputActions.Man.Enable();
  }
  private void Update() {

    horizontalInput = manInput.GetDir();
    currentSpeed = IsGrounded() ? speed : jumpSpeed;
    horizontalMovement = new Vector2(horizontalInput * currentSpeed, body.velocity.y);
    body.velocity = horizontalMovement;
    if(horizontalInput > 0.06f) {
      transForm.localScale = new Vector3(1, transForm.localScale.y, transForm.localScale.z);
    }
    else if (horizontalInput < -0.06f) {
      transForm.localScale = new Vector3(-1, transForm.localScale.y, transForm.localScale.z);
    }

    if(IsGrounded() && body.velocity.y <=0 ) {
      jumpRemaining = maxJump;
    }
    if (jumpRemaining > 0 && inputActions.Man.Jump.triggered) {
      Jump();
    }
    animator.SetBool("IsWalking", horizontalInput != 0);
    animator.SetBool("IsJumping", !IsGrounded());
  }

  public void Jump() {
//    SoundManager.instance.PlaySound(jump);
    body.velocity = new Vector2(body.velocity.x, force);
    jumpRemaining -= 1;
  }
   private bool IsGrounded()  {
    RaycastHit2D raycastHit2D = Physics2D.BoxCast(boxCollider2D.bounds.center, boxCollider2D.bounds.size, 0, Vector2.down, 0.1f, groundLayer);
    return raycastHit2D.collider != null;
   }
   private bool IsWall()  {
    RaycastHit2D raycastHit2D = Physics2D.BoxCast(boxCollider2D.bounds.center, boxCollider2D.bounds.size, 0, new Vector2(transform.localScale.x, 0), 0.5f, wallLayer);
    return raycastHit2D.collider != null;
   }

  public bool CanAttack() {
    return horizontalInput == 0 && IsGrounded() && !IsWall();
  }
  }
