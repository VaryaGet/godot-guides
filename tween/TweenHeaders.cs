using Godot;
using System;

[Tool]
public static class TweenHeaders
{
    public static void AddHeaders(this Node2D obj, int cellSize)
    {
        var types = Enum.GetValues<Tween.TransitionType>();
        var eases = Enum.GetValues<Tween.EaseType>();

        for (var i = 0; i < types.Length; i++)
        {
            var label = new Label();
            label.Text = types[i].ToString();
            label.Position = new Vector2(
                (i + 1) * cellSize,
                0
            );
            label.Size = new Vector2(cellSize, cellSize);
            label.HorizontalAlignment = HorizontalAlignment.Center;
            label.VerticalAlignment = VerticalAlignment.Center;

            obj.AddChild(label);
        }

        for (var j = 0; j < eases.Length; j++)
        {
            var label = new Label();
            label.Text = eases[j].ToString();
            label.Position = new Vector2(
                0,
                (j + 1) * cellSize
            );
            label.Size = new Vector2(cellSize, cellSize);
            label.HorizontalAlignment = HorizontalAlignment.Center;
            label.VerticalAlignment = VerticalAlignment.Center;
            obj.AddChild(label);
        }
    }

    public static void Draw(this Node2D obj, int cellSize)
    {
        var types = Enum.GetValues<Tween.TransitionType>();
        var eases = Enum.GetValues<Tween.EaseType>();

        var cols = types.Length + 1;
        var rows = eases.Length + 1;

        var color = new Color(1, 1, 1, 0.15f);

        for (var x = 0; x <= cols; x++)
        {
            var px = x * cellSize;
            obj.DrawLine(
                new Vector2(px, 0),
                new Vector2(px, rows * cellSize),
                color, 2
            );
        }

        for (var y = 0; y <= rows; y++)
        {
            var py = y * cellSize;
            obj.DrawLine(
                new Vector2(0, py),
                new Vector2(cols * cellSize, py),
                color, 2
            );
        }
    }
}
