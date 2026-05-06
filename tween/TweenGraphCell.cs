using Godot;
using System;

[Tool]
public partial class TweenGraphCell : Node2D
{
    [Export] public Tween.TransitionType Transition;
    [Export] public Tween.EaseType Ease;

    [Export] public int Size = 180;
    [Export] public int Steps = 60;

    [Export] public Color LineColor = Colors.Cyan;
    [Export] public Color BorderColor = new(1, 1, 1, 0.2f);

    public override void _Ready()
    {
        QueueRedraw();
    }

    public override void _Draw()
    {
        var prev = Vector2.Zero;

        for (var i = 0; i <= Steps; i++)
        {
            var t = i / (float)Steps;

            var value = Tween.InterpolateValue(
                0f,
                1f,
                t,
                1.0f,
                Transition,
                Ease
            );

            var x = t * Size;
            var y = Size - value.AsSingle() * Size;

            var point = new Vector2(x, y);

            if (i > 0)
            {
                DrawLine(prev, point, LineColor, 2);
            }

            prev = point;
        }

        // рамка
        DrawRect(new Rect2(0, 0, Size, Size), BorderColor, false);
    }
}
