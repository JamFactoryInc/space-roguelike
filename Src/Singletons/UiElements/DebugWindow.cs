using Godot;

namespace SpaceRoguelike;

public partial class DebugWindow: Control
{
    
    public override void _Ready()
    {
        
        
        var winButton = (Button) FindChild("WinButton");
        var loseButton = (Button) FindChild("LoseButton");

        winButton.Pressed += () => GameState.Instance.Transition(StateTransition.WinBattle);
        loseButton.Pressed += () => GameState.Instance.Transition(StateTransition.LoseBattle);
        
        var stateLabel = (Label) FindChild("StateLabel");
        GameState.Instance.OnStateChangeEvent += state => stateLabel.Text = state.ToString();

        if (!OS.IsDebugBuild())
        {
            Visible = false;
        }

        
    }
}