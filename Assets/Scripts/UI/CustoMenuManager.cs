using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;


[System.Serializable]
public class PlayerColor
{
    public Material LanceMat;
    public Material HorseMat;
    public Material KnightMat;
}

public class CustoMenuManager : MonoBehaviour
{
    [SerializeField] private Animator WeaponAnimator;
    [SerializeField] private Animator ColorAnimator;
    [SerializeField] private Animator TrailAnimator;
    [SerializeField] private Animator ReadyAnimator;
    [SerializeField] private GridLayoutGroup weaponGridLayout;
    [SerializeField] private GridLayoutGroup trailGridLayout;
    [SerializeField] private GridLayoutGroup colorGridLayout;
    [SerializeField] private float SelectedYSpacing = 83;
    [SerializeField] private float UnselectedYSpacing = 3;


    [SerializeField] private GameObject weaponParent;
    [SerializeField] private CustoButton[] weaponButtons;
    [SerializeField] private GameObject trailParent;
    [SerializeField] private CustoButton[] trailButtons;
    [SerializeField] private GameObject colorParent;
    [SerializeField] private CustoButton[] colorButtons;
    [SerializeField] private PlayerColor[] colors;
    private Dictionary<CustoButton, Material[]> colorsDict = new();

    public static event Action Ready;
    public static event Action UnReady;

    [SerializeField] private SkinnedMeshRenderer PrevisuMesh;
    [SerializeField] private Animator PrevisuAnimator;

    private bool isSelected;
    private CustoButton currentWeaponSelect;
    private CustoButton currentTrailSelect;
    private CustoButton currentColorSelect;
    
    

    private void OnEnable()
    {
        foreach (CustoButton button in weaponButtons)
        {
            button.OnBtnEquip += btnEquiped;
            button.OnBtnSelected += btnSelected;
        }
        foreach (CustoButton button in trailButtons)
        {
            button.OnBtnEquip += btnEquiped;
            button.OnBtnSelected += btnSelected;
        }
        foreach (CustoButton button in colorButtons)
        {
            button.OnBtnEquip += btnEquiped;
            button.OnBtnSelected += btnSelected;
        }
    }
    
    
    private void OnDisable()
    {
        foreach (CustoButton button in weaponButtons)
        {
            button.OnBtnEquip -= btnEquiped;
            button.OnBtnSelected -= btnSelected;
        }foreach (CustoButton button in trailButtons)
        {
            button.OnBtnEquip -= btnEquiped;
            button.OnBtnSelected -= btnSelected;
        }foreach (CustoButton button in colorButtons)
        {
            button.OnBtnEquip -= btnEquiped;
            button.OnBtnSelected -= btnSelected;
        }
    }

    private void btnEquiped(CustoButton btn)
    {
        CustoButton currentSelect = GetCurrentSelect();
        
        if (currentSelect!=null&& btn != currentSelect)
        {
            currentSelect.deselec();
        }

        if (currentState == CustoState.Color)
        {
            PrevisuMesh.materials = colorsDict[btn];
        }
        
        SetCurrentSelect(btn);

        GridLayoutGroup gridLayout = GetCurrentLayout();
        
        gridLayout.spacing = new Vector2(gridLayout.spacing.x, UnselectedYSpacing);
    }


    private GridLayoutGroup GetCurrentLayout()
    {
        switch (currentState)
        {
            case CustoState.Weapon:
                return weaponGridLayout;
                break;
            case CustoState.Color:
                return colorGridLayout;
                break;
            case CustoState.Trail:
                return trailGridLayout;
                break;
            case CustoState.Ready:
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }

        return null;
    }
    private void SetCurrentSelect(CustoButton btn)
    {
        switch (currentState)
        {
            case CustoState.Weapon:
                currentWeaponSelect = btn;
                break;
            case CustoState.Color:
                currentColorSelect = btn;
                break;
            case CustoState.Trail:
                currentTrailSelect = btn;
                break;
            case CustoState.Ready:
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    private CustoButton GetCurrentSelect()
    {
        switch (currentState)
        {
            case CustoState.Weapon:
                return currentWeaponSelect;
                break;
            case CustoState.Color:
                return currentColorSelect;
                break;
            case CustoState.Trail:
                return currentTrailSelect;
                break;
            case CustoState.Ready:
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }

        return null;
    }

    private CustoButton[] GetCurrentButtons()
    {
        switch (currentState)
        {
            case CustoState.Weapon:
                return weaponButtons;
                break;
            case CustoState.Color:
                return colorButtons;
                break;
            case CustoState.Trail:
                return trailButtons;
                break;
            case CustoState.Ready:
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }

        return null;
    }
    
    private void btnSelected(CustoButton btn)
    {
        CustoButton[] buttons = GetCurrentButtons();
        
        CustoButton currentSelect = GetCurrentSelect();
        foreach (CustoButton btns in buttons)
        {
            if (btns != btn && btns!=currentSelect)
            {
                btns.deselec();
            }
        }

        GridLayoutGroup gridLayout = GetCurrentLayout();
        
        gridLayout.spacing = new Vector2(gridLayout.spacing.x, SelectedYSpacing);
    }

    private enum CustoState
    {
        Weapon,
        Color,
        Trail,
        Ready
    }

    private CustoState currentState = CustoState.Weapon;


    private void Start()
    {
        for (int i = 0; i < colorButtons.Length; i++)
        {
            if (i > colors.Length) break;
            
            colorsDict.Add(colorButtons[i], new []
            {
                colors[i].LanceMat,
                colors[i].HorseMat,
                colors[i].KnightMat
            });
        }
    }

    public void LeftArrow()
    {
        switch (currentState)
        {
            case CustoState.Weapon:
                break;
            case CustoState.Color:
                SwitchState(CustoState.Weapon);
                break;
            case CustoState.Trail:
                SwitchState(CustoState.Color);
                break;
            case CustoState.Ready:
                SwitchState(CustoState.Trail);
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }
    
    public void RightArrow()
    {
        switch (currentState)
        {
            case CustoState.Weapon:
                SwitchState(CustoState.Color);
                break;
            case CustoState.Color:
                SwitchState(CustoState.Trail);
                break;
            case CustoState.Trail:
                SwitchState(CustoState.Ready);
                
                break;
            case CustoState.Ready:
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }
    
    private void SwitchState(CustoState state)
    {
        
        switch (state)
        {
            case CustoState.Weapon:
                
                weaponGridLayout.gameObject.SetActive(true);
                trailGridLayout.gameObject.SetActive(false);
                colorGridLayout.gameObject.SetActive(false);
                
                WeaponAnimator.SetTrigger("T_ComingBack");
                ColorAnimator.SetTrigger("T_OutMenu");
                
                PrevisuAnimator.SetTrigger("T_toWeapons");
                
                break;
            case CustoState.Color:

                if (currentState == CustoState.Weapon)
                {
                    WeaponAnimator.SetTrigger("T_Leaving");
                    ColorAnimator.SetTrigger("T_OpeningMenu");
                    
                    PrevisuAnimator.SetTrigger("T_toColor");
                }
                else
                {
                    ColorAnimator.SetTrigger("T_ComingBack");
                    TrailAnimator.SetTrigger("T_OutMenu");
                    
                    PrevisuAnimator.SetTrigger("T_BackToColor");
                }
                
                weaponGridLayout.gameObject.SetActive(false);
                trailGridLayout.gameObject.SetActive(false);
                colorGridLayout.gameObject.SetActive(true);
                
                break;
            case CustoState.Trail:
                
                if (currentState == CustoState.Color)
                {
                    ColorAnimator.SetTrigger("T_Leaving");
                    TrailAnimator.SetTrigger("T_OpeningMenu");
                    
                    PrevisuAnimator.SetTrigger("T_toTrail");
                }

                if (currentState == CustoState.Ready)
                {
                    
                    TrailAnimator.SetTrigger("T_ComingBack");
                    ReadyAnimator.SetTrigger("T_BackFromReady");
                    
                    UnReady?.Invoke();
                }
                
                weaponGridLayout.gameObject.SetActive(false);
                trailGridLayout.gameObject.SetActive(true);
                colorGridLayout.gameObject.SetActive(false);
                break;
            case CustoState.Ready:
                
                ReadyAnimator.SetTrigger("T_Ready");
                TrailAnimator.SetTrigger("T_Leaving");
                
                Ready?.Invoke();
                
                break;
                
            default:
                throw new ArgumentOutOfRangeException(nameof(state), state, null);
        }

        currentState = state;
    }

    public void ResetMenu()
    {
        WeaponAnimator.SetTrigger("T_OpeningMenu");
        weaponGridLayout.gameObject.SetActive(true);
        trailGridLayout.gameObject.SetActive(false);
        colorGridLayout.gameObject.SetActive(false);
        ColorAnimator.ResetControllerState();
        WeaponAnimator.ResetControllerState();
        TrailAnimator.ResetControllerState();
        ReadyAnimator.ResetControllerState();
        PrevisuAnimator.ResetControllerState();
        currentState = CustoState.Weapon;
    }
    
}
