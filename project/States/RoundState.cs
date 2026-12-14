
namespace project.States;

using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using project.Entities;
using project.View;

/// <summary>
/// Handles input and connects the active Blackjack round to the view.
/// </summary>
public class RoundState : IGameState
{
    private readonly Table _table;
    private readonly TableView _tableView;

    private MouseState mouse;

    private readonly Func<Vector2, Vector2> _toUiPosition;
    private MouseState _previousMouse;

    private Round CurrentRound => _table.CurrentRound
        ?? throw new InvalidOperationException("No active round.");

    /// <summary>
    /// Creates the playing state for an existing game session.
    /// </summary>
    public RoundState(Run run, TableView tableView, Func<Vector2, Vector2> toUiPosition)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(tableView);
        ArgumentNullException.ThrowIfNull(toUiPosition);

        _table = run.Table;
        _tableView = tableView;
        _toUiPosition = toUiPosition;
    }

    /// <summary>
    /// Starts the first round when this state becomes active.
    /// </summary>
    public void Enter()
    {
        StartNextRound();
        _previousMouse = Mouse.GetState();
    }

    /// <summary>
    /// Processes a single player action per key press.
    /// </summary>
    public void Update(GameTime gameTime)
    {
        mouse = Mouse.GetState();

        Vector2 mousePosition = _toUiPosition(
            new Vector2(mouse.X, mouse.Y));

        bool DrawClicked = _tableView.DrawButton.Update(
            mousePosition, mouse, _previousMouse);

        bool StayClicked = _tableView.StayButton.Update(
            mousePosition, mouse, _previousMouse);

        _previousMouse = mouse;

        if (DrawClicked)
        {
            _table.Player.DrawCard(_table.Deck);
        }
        else if (StayClicked)
        {
          // start the dealer pick
          
        }

        UpdateView(gameTime);
    }   
    

    /// <summary>
    /// Restores the deck when leaving the playing state.
    /// </summary>
    public void Exit()
    {
        _table.Leave();
    }

    /// <summary>
    /// Draws the current table.
    /// </summary>
    public void Draw(SpriteBatch spriteBatch)
    {
        _tableView.Draw(spriteBatch);
    }

    /// <summary>
    /// Deals the next round and refreshes the view.
    /// </summary>
    private void StartNextRound()
    {
        _table.StartNextRound();
        ShowNextRound();
    }

    /// <summary>
    /// Refreshes the cards and status displayed by the table view.
    /// </summary>
    private void ShowNextRound()
    {
        _tableView.ShowRound(CurrentRound);
    }
     /// <summary>
    /// Refreshes the cards and status displayed by the table view.
    /// </summary>
    private void UpdateView(GameTime gameTime)
    {
        _tableView.Update(gameTime, CurrentRound);
    }

}
