using Godot;

namespace SpaceRoguelike;

public partial class Homeworld: Control
{
    public override void _Ready()
    {
        var embarkButton = (Button) FindChild("EmbarkButton");

        embarkButton.Pressed += () => GameState.Instance.Transition(StateTransition.LeaveHomeworld);
        
        GameState.Instance.OnStateChangeEvent += OnStateChange;
    }
    
    private void OnStateChange(State newState)
    {
        this.Visible = newState == State.Homeworld;
        Debug.Log($"Homeworld visible: {this.Visible}");
    }
}