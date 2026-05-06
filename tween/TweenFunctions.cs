using Godot;
using System;

[Tool]
public partial class TweenFunctions : Node2D
{
    [Export] public int CellSize = 180;

    public override void _Ready()
    {
        CreateTable();
        this.AddHeaders(CellSize);
        QueueRedraw();
    }

    private void CreateTable()
    {
        var types = Enum.GetValues<Tween.TransitionType>();
        var eases = Enum.GetValues<Tween.EaseType>();

        var offset = (int)(CellSize / 1.5f);
        for (var i = 0; i < types.Length; i++)
        {
            for (var j = 0; j < eases.Length; j++)
            {
                var cell = new TweenGraphCell
                {
                    Transition = types[i],
                    Ease = eases[j],
                    Size = offset,
                    Position = new Vector2(
                        (i + 1) * CellSize + offset / 4f,
                        (j + 1) * CellSize + offset / 4f
                    )
                };

                AddChild(cell);
            }
        }
    }

    public override void _Draw()
    {
        TweenHeaders.Draw(this, CellSize);
    }
}
