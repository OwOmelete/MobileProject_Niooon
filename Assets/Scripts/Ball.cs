using System;
using UnityEngine;
using UnityEngine.Rendering;
using Random = UnityEngine.Random;

public class Ball : MonoBehaviour
{
    [SerializeField] private Transform[] PointsList;
    [SerializeField] private Transform[] SpawnPoints;
    private Transform CurrentPoint;
    private Transform PreviousPoint;
    public Vector3 CurrentVelocity;

    [SerializeField] private SpriteRenderer sr;
    [SerializeField] private CircleCollider2D col;

    [SerializeField] private float DirectionChangeMult;
    [SerializeField] private float PointRange;
    [SerializeField] private float maxVelocity;
    [SerializeField] private float Speed;

    public bool isActive;
    private bool canSpawn;


    Vector3 PreviousPosition;


    [SerializeField] private float MinRespawnTime;
    [SerializeField] private float MaxRespawnTime;
    [SerializeField] private AnimationCurve RespawnChanceCurve;


    private float CurrentRespawnTime;

    private float LastDeactivation;

    private void OnEnable()
    {
        MenuManager.OnRoundTransitionEnd += OnRoundEnd;
        PlayerController.OnDash += OnDash;
        
    }
    private void OnDisable()
    {
        MenuManager.OnRoundTransitionEnd -= OnRoundEnd;
        PlayerController.OnDash -= OnDash;
    }

    private void Start()
    {
        CurrentPoint = PointsList[0];
        DisableBall();
    }

    private void OnDash()
    {
        DisableBall();
        canSpawn = true;
    }

    private void OnRoundEnd()
    {
        DisableBall();
        isActive = true;
        canSpawn = true;
        
    }
    
    private void FixedUpdate()
    {
        if (!isActive) return;

        if (GameManager.INSTANCE.currentState != GameManager.GameState.InGame)
        {
            DisableBall();
            return;
        }
        if(Time.time > LastDeactivation + CurrentRespawnTime && canSpawn)
        {
            canSpawn = false;
            EnableBall();
        }


        ToPoint();

        transform.position += CurrentVelocity * Time.fixedDeltaTime * Speed;

        Vector3 ToTarget = CurrentPoint.position - PreviousPosition;
        Vector3 ToCurrent = CurrentPoint.position - transform.position;

        if (ToCurrent.magnitude < PointRange ||
            Vector3.Dot(ToTarget, ToCurrent) < 0)
        {
            ChangePoint();
        }
    }

    private void ChangePoint()
    {
        int idx = 0;
        bool check = false;
        while (!check)
        {
            int r = Random.Range(0, PointsList.Length);
            idx = r;

            if (PointsList[r] == CurrentPoint || PointsList[r] == PreviousPoint)
            {
                idx = r;
                continue;
            }
            else
            {
                check = true;
            }
        }

        PreviousPoint = CurrentPoint;
        CurrentPoint = PointsList[idx];

        PreviousPosition = transform.position;
    }

    public void DisableBall()
    {
        sr.enabled = false;
        col.enabled = false;

        
        if (GameManager.INSTANCE.currentState == GameManager.GameState.InGame)
        {
            CurrentRespawnTime = MinRespawnTime + ((MaxRespawnTime - MinRespawnTime) * RespawnChanceCurve.Evaluate(Random.Range(0f,1f)));
            Debug.Log(CurrentRespawnTime);
            LastDeactivation = Time.time;
        }
    }

    private void EnableBall()
    {
        if (GameManager.INSTANCE.currentState == GameManager.GameState.InGame)
        {
            transform.position = SpawnPoints[Random.Range(0, SpawnPoints.Length)].position;

            sr.enabled = true;
            col.enabled = true;   
        }
        
    }

    /*private void ToPoint()
    {

        Vector3 AddedVelocity = CurrentPoint.position - transform.position;

        float Dot = Vector3.Dot(CurrentVelocity.normalized, AddedVelocity.normalized);

        if (true)
        {
            AddedVelocity *= (5 - Mathf.Abs(Dot)) * DirectionChangeMult;
        }

        CurrentVelocity += AddedVelocity;

        Debug.Log(CurrentVelocity.magnitude);

        CurrentVelocity = Vector3.ClampMagnitude(CurrentVelocity, maxVelocity);

    }*/

    private void ToPoint()
    {
        Vector3 Direction = (CurrentPoint.position - transform.position).normalized;

        Vector3 DesiredVelocity = Direction * maxVelocity;

        CurrentVelocity = Vector3.MoveTowards(
            CurrentVelocity,
            DesiredVelocity,
            DirectionChangeMult * Time.fixedDeltaTime
        );

    }



}
