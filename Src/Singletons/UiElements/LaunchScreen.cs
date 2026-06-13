using Godot;
using System;
using SpaceRoguelike;

public partial class LaunchScreen : Control
{
    public static LaunchScreen Instance { get; private set; } = null!;
    
    public Button playButton = null!;
    public Button exitButton = null!;
    public Button moreButton = null!;
    public Button settingsButton = null!;
    
    public override void _Ready()
    {
        Instance = this;
        
        playButton = (Button) FindChild("PlayButton", recursive: true);
        exitButton = (Button) FindChild("ExitButton", recursive: true);
        moreButton = (Button) FindChild("MoreButton", recursive: true);
        settingsButton = (Button) FindChild("SettingsButton", recursive: true);

        playButton.Pressed += () => GameState.Instance.Transition(StateTransition.StartNewRun);
        exitButton.Pressed += () => GetTree().Quit();
        moreButton.Pressed += () => Debug.Err("'More' button not implemented");
        settingsButton.Pressed += () => Debug.Err("'Settings' button not implemented");

        GameState.Instance.OnStateChangeEvent += UpdateState;
    }

    public void UpdateState(State newState)
    {
        Debug.Log($"launch screen: {newState}");
        Instance.Visible = newState == State.MainMenu;
    }
}
