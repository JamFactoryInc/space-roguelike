using Godot;
using System;
using SpaceRoguelike;

public partial class InfoBar : PanelContainer
{
    public static InfoBar Instance { get; private set; } = null!;

    public Label moneyLabel = null!;
    
    public override void _Ready()
    {
        Instance = this;
        
        moneyLabel = (Label) FindChild("MoneyLabel", recursive: true);

        GameState.Instance.OnStateChangeEvent += UpdateState;
    }

    public void UpdateState(State newState)
    {
        Debug.Log($"infobar: {newState}");
        Instance.Visible = newState switch
        {
            State.Station or State.Battle or State.Homeworld or State.BetweenLevels => true,
            _ => false,
        };
    }
}
