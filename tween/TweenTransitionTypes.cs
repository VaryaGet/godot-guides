using Godot;
using System;

[Tool]
public partial class TweenTransitionTypes : Node2D
{
    [Export] public AnimationType AnimType = AnimationType.Rotation;
    [Export] public Texture2D Texture;
    [Export] public int CellSize = 180;

    [Export(PropertyHint.Range, "0.01,5,0.1")]
    public float Duration = 1;

    public override void _Ready()
    {
        var s = new Sprite2D();
        s.Texture = Texture;
        s.Position = new Vector2(CellSize / 2f, CellSize / 2f);
        AddChild(s);

        this.AddHeaders(CellSize);
        CreateSprites();

        QueueRedraw();
    }

    public override void _Process(double delta)
    {
        if (GetTree().GetNodeCountInGroup("sprites") == 0)
        {
            CreateSprites();
            QueueRedraw();
        }
    }

    private void CreateSprites()
    {
        var types = Enum.GetValues<Tween.TransitionType>();
        for (var i = 0; i < types.Length; i++)
        {
            var eases = Enum.GetValues<Tween.EaseType>();
            for (var j = 0; j < eases.Length; j++)
            {
                var s = new Sprite2D();
                s.Texture = Texture;
                s.Position = new Vector2((i + 1.5f) * CellSize, (j + 1.5f) * CellSize);
                s.AddToGroup("sprites");
                AddChild(s);
                switch (AnimType)
                {
                    case AnimationType.Rotation:
                        AddRotationTween(s, types[i], eases[j]);
                        break;
                    case AnimationType.Scale:
                        AddScaleTween(s, types[i], eases[j]);
                        break;
                    case AnimationType.Color:
                        AddColorTween(s, types[i], eases[j]);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
        }
    }

    private void AddRotationTween(Sprite2D sprite2D, Tween.TransitionType tweenType, Tween.EaseType easeType)
    {
        var tween = GetTree().CreateTween().BindNode(sprite2D).SetTrans(tweenType).SetEase(easeType);
        tween.TweenProperty(sprite2D, "rotation", Mathf.Pi / 2, Duration);
        tween.TweenProperty(sprite2D, "rotation", 0, Duration);
        tween.TweenCallback(Callable.From(sprite2D.QueueFree)).SetDelay(0);
    }

    private void AddScaleTween(Sprite2D sprite2D, Tween.TransitionType tweenType, Tween.EaseType easeType)
    {
        var tween = GetTree().CreateTween().BindNode(sprite2D).SetTrans(tweenType).SetEase(easeType);
        tween.TweenProperty(sprite2D, "scale", Vector2.One / 2f, Duration);
        tween.TweenProperty(sprite2D, "scale", Vector2.One, Duration);
        tween.TweenCallback(Callable.From(sprite2D.QueueFree)).SetDelay(0);
    }

    private void AddColorTween(Sprite2D sprite2D, Tween.TransitionType tweenType, Tween.EaseType easeType)
    {
        var tween = GetTree().CreateTween().BindNode(sprite2D).SetTrans(tweenType).SetEase(easeType);
        tween.TweenProperty(sprite2D, "modulate", Colors.Red, Duration);
        tween.TweenProperty(sprite2D, "modulate", Colors.White, Duration);
        tween.TweenCallback(Callable.From(sprite2D.QueueFree)).SetDelay(0);
    }

    public enum AnimationType
    {
        Rotation,
        Scale,
        Color
    }

    public override void _Draw()
    {
        TweenHeaders.Draw(this, CellSize);
    }
}
