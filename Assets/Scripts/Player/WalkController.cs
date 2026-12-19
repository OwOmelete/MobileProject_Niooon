using System;
using System.Collections;
using UnityEngine;

public class WalkController : MonoBehaviour
{
    [SerializeField] private float WalkSpeed;
    public Player player;
    
    public Stick stick;
    public LayerMask collisionMask;

    private Vector2 CurrentDirection;
    private float CurrentSpeed;
    [SerializeField] private CircleCollider2D Col;
    private SpriteRenderer sr;
    private Color baseColor;

    private bool isLaunched;

    private float lastEjectTime;
    [SerializeField] private float DelayForMount;

    private Vector2 Input;

    private Vector2 DashDir;
    private bool isDashing;
    [SerializeField] private float DashCooldown;
    [SerializeField] private float DashDuration;
    [SerializeField] private float DashSpeed;
    [SerializeField, Range(0, 1)] private float BounceCoefficient;
    [SerializeField] private float MaxDeceleration;
    [SerializeField] private AnimationCurve DecelerationCurve;
    [SerializeField] private float LaunchSpeedToStop;
    private float lastButtonPress;
    [SerializeField] private float TimeForDashInput;
    [SerializeField] private Animator animator;
    
    
    private float LastDashTime = -1000;

    private bool mount;
    private bool mountCheck;

    private Player _player;
    private Collider2D coll;
    
    
    private Coroutine dmgCoroutine;


    private void Start()
    {
        
    }

    IEnumerator damageAnim()
    {
        while(player.isImmune)
        {
            sr.color = Color.white;
            yield return new WaitForSeconds(0.2f);
            sr.color = baseColor;
            yield return new WaitForSeconds(0.2f);
        }
    }

    private void Update()
    {
        if (player.IsController)
        {
            if (player.gamepad.xButton.wasPressedThisFrame)
            {
                Dash();
            }
        }
    }

    private void FixedUpdate()
    {
        if (Time.time > lastEjectTime + DelayForMount && mountCheck)
        {
            mountCheck = false;
            if (mount)
            {
                mount = false;
                _player.OnHorse();
            }
        }
        
        
        if(CurrentSpeed <= LaunchSpeedToStop)
        {
            player.isImmune = false;
            isLaunched = false;
            CurrentSpeed = 0;
            animator.SetTrigger("Impact");
        }

        if (isLaunched)
        {
            CurrentSpeed -= MaxDeceleration * Time.fixedDeltaTime;
            checkBounce();
            FinalMovement();
            return;
        }

        Input = stick.Direction.normalized;

        if (player.IsController)
        {
            Input = player.gamepad.leftStick.value;
        }
        
        if (player.isControllInverted) Input = -Input;
        

        if(isDashing && Time.time > LastDashTime + DashDuration)
        {
            if (player.isImmune)
            {
                player.isImmune = false;
            }
            isDashing = false;
        }

        CurrentDirection = Input;
        
        CurrentSpeed = WalkSpeed;
        
        FinalMovement();
    }

    private void OnEnable()
    {
        player.button.onClick.AddListener(Dash);
    }

    private void OnDisable()
    {
        player.button.onClick.RemoveListener(Dash);
    }

    private void Dash()
    {
        if(Time.time > LastDashTime + DashCooldown && Time.time < lastButtonPress + TimeForDashInput)
        {
            player.isImmune = true;
            isDashing = true;
            LastDashTime = Time.time;
            DashDir = CurrentDirection;
            animator.SetTrigger("IsDash");
            PlayCoroutine();
        }
        lastButtonPress = Time.time;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Hurtbox") && Time.time > lastEjectTime + DelayForMount)
        {
            Player p = other.transform.parent.parent.parent.GetComponent<Player>();
            if (p.ID == player.ID)
            {
                mount = false;
                p.OnHorse();
            }
        }
        else if(other.CompareTag("Hurtbox"))
        {
            _player = other.transform.parent.parent.parent.GetComponent<Player>();
            if (_player.ID == player.ID)
            {
                coll = other;
                mount = true;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other == coll)
        {
            mount = false;
        }
    }

    private void checkBounce()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position + (Vector3)CurrentDirection* Col.radius * transform.localScale.x * 1.1f, CurrentDirection, CurrentSpeed * Time.fixedDeltaTime, collisionMask);
        if (hit)
        {
            CurrentDirection = Vector2.Reflect(CurrentDirection, hit.normal);
            CurrentSpeed *= BounceCoefficient;
        }
    }


    private void FinalMovement()
    {
        Vector3 Displacement;
        if (isDashing)
        {
             Displacement = (Vector3)(DashDir * CurrentSpeed * Time.fixedDeltaTime * DashSpeed);
        }
        else
        {
            Displacement = (Vector3)(CurrentDirection * CurrentSpeed * Time.fixedDeltaTime);
        }

        animator.SetBool("IsRunning", (Displacement.magnitude > 0.1f));
        
        transform.position += Displacement;
    }
    
    /*private bool PositionInterpolation()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position + (Vector3)CurrentDirection* collider.radius * transform.localScale.x, CurrentDirection, CurrentSpeed * Time.fixedDeltaTime, collisionMask);

        if (hit)
        {
            transform.position = hit.point ;
            return true;
        }

        return false;
    }*/

    public void PlayerLaunched(Vector2 dir, float speed)
    {
        if (!sr)
        {
            sr = GetComponent<SpriteRenderer>();
            baseColor = sr.color;
        }

        animator.SetTrigger("IsAir");
        
        lastEjectTime = Time.time;
        player.isImmune = true;

        mountCheck = true;

        isLaunched = true;
        CurrentDirection = dir;
        CurrentSpeed = speed;

        PlayCoroutine();

    }

    private void PlayCoroutine()
    {
        if (dmgCoroutine != null)
        { 
            StopCoroutine(dmgCoroutine);
        }

        dmgCoroutine = StartCoroutine(damageAnim());
    }
}
