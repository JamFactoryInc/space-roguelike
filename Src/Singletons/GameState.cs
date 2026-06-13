using System;
using System.Collections.Generic;
using Godot;
using SpaceRoguelike.Assets;

namespace SpaceRoguelike;

public enum State
{
    Init,
    MainMenu,
    Battle,
    Station,
    BetweenLevels,
    Homeworld,
    ExitApplication,
    InvalidState,
    Paused,
}

public enum StateTransition
{
    MainMenu,
    StartNewRun,
    LeaveHomeworld,
    ContinueRun,
    StartBattle,
    EnterStation,
    LeaveStation,
    WinBattle,
    LoseBattle,
    ExitApplication,
    ExitDialogue,
}

public partial class GameState: Node
{
    public static GameState Instance { get; private set; } = null!;
    
    private State currentState = State.Init;
    private RunState runState = new();
    
    public delegate void OnStateChange(State newState);
    public event OnStateChange OnStateChangeEvent = _ => { };

    public override void _EnterTree()
    {
        AssetRegistrar.InitRegistries();
        Instance = this;
    }

    public override void _Input(InputEvent e)
    {
        if (e.IsActionPressed("Escape"))
        {
            Instance.Transition(StateTransition.MainMenu);
        }
    }

    public override void _Ready()
    {
        CallDeferred(nameof(FinishInit));
    }

    public void FinishInit()
    {
        Debug.Log("Finished Init");
        Instance.Transition(StateTransition.MainMenu);
    }

    public void Transition(StateTransition transition)
    {
        
        var newState = (currentState, transition) switch
        {
            (State.MainMenu, StateTransition.ExitApplication) => ExitApplication(),
            (_, StateTransition.MainMenu) => MainMenu(),
            (_, StateTransition.StartNewRun) => StartNewRun(),
            (State.Homeworld, StateTransition.LeaveHomeworld) => LeaveHomeworld(),
            (State.BetweenLevels, StateTransition.StartBattle) => StartBattle(),
            (State.Battle, StateTransition.WinBattle) => WinBattle(),
            (State.Battle, StateTransition.LoseBattle) => LoseBattle(),
            (State.BetweenLevels, StateTransition.EnterStation) => EnterStation(),
            (State.Station, StateTransition.LeaveStation) => LeaveStation(),
            _ => ((Func<State>)(() =>
            {
                Debug.Err($"Invalid state transition: {currentState} via {transition}");
                return currentState;
            }))()
        };
        
        var isStateChanged = this.currentState != newState;
        this.currentState = newState;
        
        if (isStateChanged)
        {
            OnStateChangeEvent.Invoke(this.currentState);
        }
    }
    
    private static State ExitApplication()
    {
        return State.ExitApplication;
    }
    
    private static State StartNewRun()
    {
        return State.Homeworld;
    }
    
    private static State LeaveHomeworld()
    {
        return State.BetweenLevels;
    }
    
    private static State StartBattle()
    {
        return State.Battle;
    }
    
    private static State WinBattle()
    {
        return State.Station;
    }
    
    private static State LoseBattle()
    {
        return State.MainMenu;
    }
    
    private static State EnterStation()
    {
        return State.Station;
    }
    
    private static State LeaveStation()
    {
        return State.BetweenLevels;
    }
    
    private static State MainMenu()
    {
        return State.MainMenu;
    }
    
    private State Noop()
    {
        return this.currentState;
    }
}