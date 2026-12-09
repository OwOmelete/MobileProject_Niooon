using UnityEngine;
using UnityEngine.Rendering;

public class Ball : MonoBehaviour
{
    [SerializeField] private Transform[] PointsList;
    private Transform CurrentPoint;
    public Vector3 CurrentVelocity;

    [SerializeField] private float DirectionChangeMult;
    [SerializeField] private float PointRange;
    [SerializeField] private float maxVelocity;
    [SerializeField] private float Speed;



    Vector3 PreviousPosition;

    private void Start()
    {
        CurrentPoint = PointsList[0];
    }

    private void FixedUpdate()
    {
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
        int r = Random.Range(0, PointsList.Length);
        CurrentPoint = PointsList[r];
        PreviousPosition = transform.position;
    }

    public void DisableBall()
    {
        gameObject.SetActive(false);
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
