using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    [Header("Movements")]
    [HideInInspector] public float maxSpeed;
    [HideInInspector] public float maxRotationSpeed = 0.04f;

    [HideInInspector] public AnimationCurve rotationCurve;

    [HideInInspector] public float acceleration = 0.03f;

    [HideInInspector] public AnimationCurve accelerationCurve;

    [HideInInspector] public float forwardThreshold = 0.5f;
    [HideInInspector] public float slideThreshold;
    [HideInInspector] public float lowSpeedThreshold;
    [HideInInspector] public float mediumSpeedThreshold;
    [HideInInspector] public float highSpeedThreshold;
    [HideInInspector] public float lowSpeedDamage;
    [HideInInspector] public float mediumSpeedDamage;
    [HideInInspector] public float highSpeedDamage;
    [HideInInspector] public float maxAngleWhileSliding;
    [HideInInspector] public float maxDeceleration;
    [HideInInspector] public AnimationCurve decelerationCurve;

    [HideInInspector] public bool IsDead;

    [HideInInspector] public Vector2 hitDirection;
    [HideInInspector] public float hitSpeed;

    [HideInInspector] public bool canMove = true;
    private float maxHp;
    public float hp;

    [SerializeField] private GameObject HitVisu;

    [HideInInspector] public bool isImmune;

    [SerializeField] private WeaponData weaponData;
    [SerializeField] private WeaponData weaponDataSmall;

    private bool isSmall;

    [SerializeField] private float smallScaleDivider;
    
    [SerializeField] private float blinkNumberAnim = 3;

    [SerializeField] private GameObject HorseAndKnight;
    [SerializeField] private GameObject Horse;

    [HideInInspector] public Vector3 startPos;

    [SerializeField] private WalkController walkController;
    public Button button;
    
    public static Action<int> OnDeath;
    
    public bool IsController;
    public Gamepad gamepad;
    
    public int ID;

    public bool isControllInverted;
    
    [SerializeField] private Animator KillVfx;
    
    public enum Speed
    {
        stop,
        low,
        medium,
        high
    }
    
    public enum PlayerState
    {
        OnHorse,
        OnFoot
    }

    public PlayerState CurrentState = PlayerState.OnHorse;

    public Speed speedState;



    [Header("Other references")]

    [SerializeField] private TMP_Text hpDisplay;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetWeaponStats(weaponData);
        startPos = transform.position;
        if (Gamepad.all.Count >= ID)
        {
            IsController = true;
            gamepad = Gamepad.all[ID - 1];
        }
    }

    public void takeDamage(float n)
    {
        if (isImmune || n == 0) return;

        if (n == 2)
        {
            isImmune = true;
            walkController.gameObject.SetActive(false);
            OnDeath?.Invoke(ID);
            
            KillVfx.SetTrigger("Kill");
            IsDead = true;
            //gameObject.SetActive(false);
        }
        
        else if (n == 1)
        {
            if (CurrentState == PlayerState.OnHorse)
            {
                SwitchState(PlayerState.OnFoot);
                StartCoroutine(damageAnim());
            }
            else if (CurrentState == PlayerState.OnFoot)
            {
                walkController.gameObject.SetActive(false);
                IsDead = true;
                OnDeath?.Invoke(ID);
                gameObject.SetActive(false);
            }
        }
    }
    IEnumerator damageAnim()
    {
        for (int i = 0; i < blinkNumberAnim; i++)
        {
            HitVisu.SetActive(true);
            yield return new WaitForSeconds(0.2f);
            HitVisu.SetActive(false);
            yield return new WaitForSeconds(0.2f);
        }
    }

    public void OnHorse()
    {
        SwitchState(PlayerState.OnHorse);
    }

    public void ToSmall()
    {
        if (!isSmall)
        {
            transform.localScale /= smallScaleDivider;
            walkController.transform.localScale /= smallScaleDivider;
            
            GetWeaponStats(weaponDataSmall);
            isSmall = true;
        }
    }

    public void ToBig()
    {
        if (isSmall)
        {
            transform.localScale *= smallScaleDivider;
            walkController.transform.localScale *= smallScaleDivider;
            
            GetWeaponStats(weaponData);

            isSmall = false;

        }
    }
    
    
    private void SwitchState(PlayerState state)
    {
        switch (state)
        {
            case (PlayerState.OnFoot):
            {
                
                Horse.SetActive(true);
                HorseAndKnight.SetActive(false);
                
                CurrentState = PlayerState.OnFoot;
                walkController.gameObject.SetActive(true);
                walkController.transform.position = transform.position;
                walkController.enabled = true;
                walkController.PlayerLaunched(hitDirection, hitSpeed);

                break;
            }
            case (PlayerState.OnHorse):
            {
                
                Horse.SetActive(false);
                HorseAndKnight.SetActive(true);
                
                CurrentState = PlayerState.OnHorse;
                    
                walkController.enabled = false;
                walkController.gameObject.SetActive(false);

                isImmune = false;
                
                break;
            }
        }
    }

    public void ResetPlayer()
    {
        HitVisu.SetActive(false);
        
        hp = maxHp;
        transform.position = startPos;
        isImmune = false;
        SwitchState(PlayerState.OnHorse);
        UpdateHpDisplay();
        IsDead = false;
    }

    private void UpdateHpDisplay()
    {
    }

    public void GetWeaponStats(WeaponData data)
    {
        maxSpeed = data.maxSpeed;
        acceleration = data.maxAcceleration;
        accelerationCurve = data.accelerationCurve;
        maxRotationSpeed = data.maxRotationSpeed;
        rotationCurve = data.rotationCurve;

        maxDeceleration = data.maxDeceleration;
        decelerationCurve = data.decelerationCurve;



        lowSpeedDamage = data.lowSpeedDamage;
        mediumSpeedDamage = data.mediumSpeedDamage;
        highSpeedDamage = data.highSpeedDamage;
        lowSpeedThreshold = data.lowSpeedPercent;
        mediumSpeedThreshold = data.mediumSpeedPercent;
        highSpeedThreshold = data.highSpeedPercent;

        forwardThreshold = data.forwardThreshold;
        slideThreshold = data.slideThreshold;

        maxAngleWhileSliding = data.MaxAngleWallStick;
        
        hp = data.hp;
        maxHp = data.hp;

        UpdateHpDisplay();
    }
}
