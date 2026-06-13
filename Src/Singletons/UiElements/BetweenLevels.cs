using Godot;

namespace SpaceRoguelike;

public partial class BetweenLevels: Control
{
    public override void _Ready()
    {
        var travelButton = (Button) FindChild("TravelButton");

        travelButton.Pressed += () => GameState.Instance.Transition(StateTransition.StartBattle);

        GameState.Instance.OnStateChangeEvent += OnStateChange;
    }

    private void OnStateChange(State newState)
    {
        this.Visible = newState == State.BetweenLevels;
        Debug.Log($"Between levels visible: {this.Visible}");
    }
}