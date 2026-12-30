using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{

    [SerializeField] private int RoundToWin;
    private int CurrentP1Score;
    private int CurrentP2Score;
    public int CurrentRound = 0;

    public MenuManager menuManager;
    [SerializeField] private TMP_Text UIScore;
    [SerializeField] private Image[] UIScoreNotches;
    [SerializeField] private TMP_Text UIRound;
    [SerializeField] private GameObject WinnerUI;

    [SerializeField] private GameObject Map;
    [SerializeField] private GameObject Confettis;
    
    [SerializeField] private Animator MenuTransitionAnimator;
    
    public static GameManager INSTANCE;

    private bool hasWinner;
    public int Winner;
    
    public event Action OnGameStart;

    public enum GameState
    {
        MainMenu,
        PreparingGame,
        InGame
    }

    public GameState currentState;


    private void Awake()
    {
        if (INSTANCE != null)
        {
            Destroy(gameObject);
        }
        INSTANCE = this;
        DontDestroyOnLoad(this);
    }

    
    private void OnEnable()
    {
        MenuManager.OnRoundTransitionEnd += EndRoundTransition;
        RoundManager.OnRoundEnd += EndRound;
    }

    private void OnDisable()
    {
        MenuManager.OnRoundTransitionEnd -= EndRoundTransition;
        RoundManager.OnRoundEnd -= EndRound;
    }
    

    public void SwitchGameState(GameState newState)
    {
        switch (newState)
        {
            case GameState.MainMenu:
                
                Map.SetActive(false);
                Confettis.SetActive(false);
                
                ResetGame();
                UpdateScore();
                
                break;
            case GameState.PreparingGame:
                break;
            case GameState.InGame:
                
                Map.SetActive(true);
                Confettis.SetActive(true);
                
                ResetGame();
                
                OnGameStart?.Invoke();
                
                
                break;
        }

        currentState = newState;
    }

    IEnumerator Transition(Action func)
    {
        MenuTransitionAnimator.SetTrigger("In");
        
        Debug.Log((MenuTransitionAnimator.GetCurrentAnimatorStateInfo(0).length));
        yield return new WaitForSeconds(MenuTransitionAnimator.GetCurrentAnimatorStateInfo(0).length);
        
        func?.Invoke();
        
        MenuTransitionAnimator.SetTrigger("Out");
    }
    
    
    
    
    public void MainToPrep()
    {
        StartCoroutine(Transition(MainToPrepSetup));
    }

    public void PrepToGame()
    {
        StartCoroutine(Transition(PrepToGameSetup));
    }
    
    public void MainToGame()
    {
        StartCoroutine(Transition(MainToGameSetup));
    }

    public void GameToMain()
    {
        StartCoroutine(Transition(GameToMainSetup));
    }
    
    public void MainToPrepSetup()
    {
        SwitchGameState(GameState.PreparingGame);
        menuManager.MainToPrepSetup();
    }

    public void PrepToGameSetup()
    {
        SwitchGameState(GameState.InGame);
        menuManager.PrepToGameSetup();
    }
    
    public void MainToGameSetup()
    {
        SwitchGameState(GameManager.GameState.InGame);
        menuManager.MainToGameSetup();
    }

    public void GameToMainSetup()
    {
        SwitchGameState(GameManager.GameState.MainMenu);
        menuManager.GameToMainSetup();
    }
    
    
    
    private void Start()
    {
        DebugManager.instance.enableRuntimeUI = false;
        UpdateScore();
        ResetScoreUi();
    }

    public void Reload()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        UpdateScore();
    }

    public void ResetGame()
    {
        CurrentP1Score = 0;
        CurrentP2Score = 0;
        CurrentRound = 1;
        hasWinner = false;
        WinnerUI.SetActive(false);
        ResetScoreUi();
        UIRound.text = "Round " + (CurrentRound);
    }

    public void AddScore(int player)
    {
        if (player == 1)
        {
            CurrentP1Score++;
        }
        else if (player == 2)
        {
            CurrentP2Score++;
        }

        if (CurrentP1Score >= RoundToWin )
        {
            hasWinner = true;
            Winner = 1;
        }
        if (CurrentP2Score >= RoundToWin )
        {
            hasWinner = true;
            Winner = 2;
        }
        
        AddScoreToUi(player);
        UpdateScore();
        CurrentRound += 1;

        if (hasWinner)
        {
            UIRound.text = "Victoire !";
        }
        else
        {
            
            UIRound.text = "Round " + (CurrentRound);
        }
    }

    private void AddScoreToUi(int player)
    {
        
        if (player == 1)
        {
            UIScoreNotches[CurrentRound-1].color = Color.blue;
        }
        else
        {
            UIScoreNotches[CurrentRound-1].color = Color.red;
        }
    }

    private void ResetScoreUi()
    {
        foreach (Image img in UIScoreNotches)
        {
            img.color = Color.gray;
        }
    }
    
    public void EndRound()
    {
        if (CurrentP1Score >= RoundToWin)
        {
            WinnerUI.SetActive(true);
            WinnerUI.transform.rotation = Quaternion.identity;
            
        }

        if (CurrentP2Score >= RoundToWin)
        {
            WinnerUI.SetActive(true);
            WinnerUI.transform.rotation = Quaternion.Euler(0,0,180);
        }
    }

    public void EndRoundTransition()
    {
        if (hasWinner)
        {
            EndGame();
        }
    }

    private void EndGame()
    {
        ResetGame();
        GameToMain();
    }

    private void UpdateScore()
    {
        UIScore.text = CurrentP1Score + " - " + CurrentP2Score;
    }
    
}
