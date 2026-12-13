using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class EventManager : MonoBehaviour
{
    [SerializeField] private PortalManager _portalManager;
    [SerializeField] private Player player1;
    [SerializeField] private Player player2;

    private Action EndEvent;


    private void Start()
    {
        GameManager.INSTANCE.OnGameStart += ChooseEvent;
    }

    private void ChooseEvent()
    {
        EndEvent?.Invoke();

        int r = Random.Range(0, 2);
        
        Debug.Log(r);
        
        if (r == 0)
        {
            PortalEvent();
            Debug.Log("portal");
        }
        else
        {
            ShrinkEvent();
            Debug.Log("shrink");
        }

    }

    private void PortalEvent()
    {
        _portalManager.IsActive = true;
        EndEvent = () => { _portalManager.IsActive = false; };
    }

    private void ShrinkEvent()
    {
        player1.ToSmall();
        player2.ToSmall();
        EndEvent = ShrinkEventRevert;
    }

    private void ShrinkEventRevert()
    {
        player1.ToBig();
        player2.ToBig();
    }

}
