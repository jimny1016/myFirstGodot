using Godot;
using System;

public partial class Main : Node
{
    [Export]
    public PackedScene MobScene { get; set; }

    private int _score;

    public void GameOver()
    {
        GetNode<Timer>("MobTimer").Stop();
        GetNode<Timer>("ScoreTimer").Stop();
        GetNode<HUD>("HUD").ShowGameOver();
        GetNode<AudioStreamPlayer>("Music").Stop();
        GetNode<AudioStreamPlayer>("DeathSound").Play();
    }

    public void NewGame()
    {
        _score = 0;

        var player = GetNode<Player>("Player");
        var startPosition = GetNode<Marker2D>("StartPosition");
        player.Start(startPosition.Position);

        GetNode<Timer>("StartTimer").Start();

        var hud = GetNode<HUD>("HUD");
        hud.UpdateScore(_score);
        hud.ShowMessage("Get Ready!");
        // Note that for calling Godot-provided methods with strings,
        // we have to use the original Godot snake_case name.
        GetTree().CallGroup("mobs", Node.MethodName.QueueFree);
        GetNode<AudioStreamPlayer>("Music").Play();
    }

    // We also specified this function name in PascalCase in the editor's connection window.
    private void OnScoreTimerTimeout()
    {
        _score++;        
        GetNode<HUD>("HUD").UpdateScore(_score);
    }

    // We also specified this function name in PascalCase in the editor's connection window.
    private void OnStartTimerTimeout()
    {
        GetNode<Timer>("MobTimer").Start();
        GetNode<Timer>("ScoreTimer").Start();
    }

    // We also specified this function name in PascalCase in the editor's connection window.
    private void OnMobTimerTimeout()
    {
        if (MobScene == null)
        {
            GD.PushError("MobScene 尚未在 Inspector 指定。");
            return;
        }

        var mobPath = GetNodeOrNull<Path2D>("MobPath");

        if (mobPath == null)
        {
            GD.PushError("找不到 MobPath，請確認節點名稱與型別。");
            return;
        }

        if (mobPath.Curve == null)
        {
            GD.PushError("MobPath 沒有設定 Curve2D。");
            return;
        }

        int pointCount = mobPath.Curve.PointCount;
        float bakedLength = mobPath.Curve.GetBakedLength();

        GD.Print(
            $"MobPath point count: {pointCount}, " +
            $"baked length: {bakedLength}"
        );

        if (pointCount < 2)
        {
            GD.PushError(
                $"MobPath 只有 {pointCount} 個點，至少需要兩個不同位置的點。"
            );
            return;
        }

        if (bakedLength <= 0.001f)
        {
            GD.PushError(
                "MobPath 的總長度為 0。可能沒有畫路徑，或所有點都重疊。"
            );
            return;
        }

        var mobSpawnLocation =
            GetNodeOrNull<PathFollow2D>("MobPath/MobSpawnLocation");

        if (mobSpawnLocation == null)
        {
            GD.PushError(
                "找不到 MobPath/MobSpawnLocation，" +
                "請確認 PathFollow2D 是 MobPath 的子節點。"
            );
            return;
        }

        Mob mob = MobScene.Instantiate<Mob>();

        mobSpawnLocation.ProgressRatio = GD.Randf();

        float direction =
            mobSpawnLocation.Rotation + Mathf.Pi / 2.0f;

        mob.Position = mobSpawnLocation.Position;

        direction += (float)GD.RandRange(
            -Mathf.Pi / 4.0,
            Mathf.Pi / 4.0
        );

        mob.Rotation = direction;

        var velocity = new Vector2(
            (float)GD.RandRange(150.0, 250.0),
            0.0f
        );

        mob.LinearVelocity = velocity.Rotated(direction);

        AddChild(mob);
    }

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
