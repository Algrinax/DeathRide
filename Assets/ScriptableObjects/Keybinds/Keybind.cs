using System;
using UnityEngine;



[Serializable]
public class Keybind
{
    public KeyCode keyCode;
    public Action action;
}

public enum Action
{
    EnterMontage,Pause,ExitDemontageState,SwitchDemontageSelection,ConfirmDemontageChoice
}
