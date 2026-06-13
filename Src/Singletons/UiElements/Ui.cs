using Godot;

namespace SpaceRoguelike;

public partial class Ui: Control
{
    public static Ui Instance { get; private set; } = null!;

    public override void _EnterTree()
    {
        Instance = this;
    }
    
    
}