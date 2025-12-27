using Godot;
using System;

public partial class Main : Node
{
    // Constants
    private const double TIME_SCALE = .5;

    // Logic
    private bool paused = true;
    private double tick = 0;
    private double currentTimeScale = TIME_SCALE;
    private DateTime dateTime = new DateTime(1337, 1, 1);

    // Controls
    private Label date;
    private Label gameState;

    private Button timeScalePause;
    private Button timeScale1;
    private Button timeScale2;
    private Button timeScale3;
    private Button timeScale4;
    private Button timeScale5;

    public override void _Ready()
    {
        date = GetNode<Label>("%Date");
        gameState = GetNode<Label>("%GameState");

        timeScalePause = GetNode<Button>("%TimeScalePause");
        timeScale1 = GetNode<Button>("%TimeScale1");
        timeScale2 = GetNode<Button>("%TimeScale2");
        timeScale3 = GetNode<Button>("%TimeScale3");
        timeScale4 = GetNode<Button>("%TimeScale4");
        timeScale5 = GetNode<Button>("%TimeScale5");

        timeScalePause.Pressed += OnTimeScalePause;
        timeScale1.Pressed += OnTimeScale1;
        timeScale2.Pressed += OnTimeScale2;
        timeScale3.Pressed += OnTimeScale3;
        timeScale4.Pressed += OnTimeScale4;
        timeScale5.Pressed += OnTimeScale5;
    }

    public override void _Process(double delta)
    {
        if(paused)
        {
            return;
        }

        tick += delta;
        if(tick >= currentTimeScale)
        {
            tick = 0;
            dateTime = dateTime.AddHours(1);

            date.Text = dateTime.ToString("MMMM d yyyy HH:mm");
        }
    }

    #region Events
    private void OnTimeScalePause()
    {
        paused = true;
        gameState.Text = "- Paused -";
    }

	private void OnTimeScale1()
    {
        paused = false;
        gameState.Text = "x1";
        currentTimeScale = TIME_SCALE;
    }

    private void OnTimeScale2()
    {
        paused = false;
        gameState.Text = "x2";
        currentTimeScale = TIME_SCALE / 2;
    }

    private void OnTimeScale3()
    {
        paused = false;
        gameState.Text = "x3";
        currentTimeScale = TIME_SCALE / 3;
    }

    private void OnTimeScale4()
    {
        paused = false;
        gameState.Text = "x4";
        currentTimeScale = TIME_SCALE / 4;
    }

    private void OnTimeScale5()
    {
        paused = false;
        gameState.Text = "x5";
        currentTimeScale = TIME_SCALE / 5;
    }
    #endregion
}