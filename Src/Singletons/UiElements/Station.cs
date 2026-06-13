using Godot;

namespace SpaceRoguelike;

public partial class Station: Control
{
    public override void _Ready()
    {
        var leaveButton = (Button) FindChild("LeaveButton");

        leaveButton.Pressed += () => GameState.Instance.Transition(StateTransition.LeaveStation);
        
        GameState.Instance.OnStateChangeEvent += OnStateChange;
    }
    
    private void OnStateChange(State newState)
    {
        this.Visible = newState == State.Station;
        Debug.Log($"Station visible: {this.Visible}");
    }
}