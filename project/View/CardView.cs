namespace project.View;

using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using project.Constants;
using project.Entities;
using project.Utilities;

/// <summary>
/// Draws one face-up or face-down playing card.
/// </summary>
public class CardView : IViewComponent
{
    private const float AnimationDuration = 0.4f;

    private readonly Texture2D _texture;
    private readonly Vector2 _startPosition;
    private readonly Vector2 _targetPosition;
    private readonly float _delay;

    private float _elapsedTime;

    public Rectangle Bounds { get; private set; }

    public bool IsAnimating =>
        _elapsedTime < _delay + AnimationDuration;


    /// <summary>
    /// Creates a card view using the card face or the shared card back.
    /// </summary>
    /// <param name="cardData">The card being displayed.</param>
    /// <param name="startPosition">The position in virtual table coordinates.</param>
    /// <param name="faceDown">Whether to display the card back.</param>
      public CardView(
        Card cardData,
        Vector2 startPosition,
        Vector2 targetPosition,
        bool faceDown = false,
        float delay = 0f)
    {
        _texture = AssetsManager.Instance.GetAsset(faceDown ? AssetsManager.CardBackID : cardData.CardTypeID);
        _startPosition = startPosition;
        _targetPosition = targetPosition;
        _delay = Math.Max(0f, delay);
        SetPosition(startPosition);
    }



    /// <summary>
    /// Updates the card movement animation.
    /// </summary>
    public void Update(GameTime gameTime)
    {
        if (!IsAnimating)
            return;

        _elapsedTime += (float)gameTime.ElapsedGameTime.TotalSeconds;

        float progress = MathHelper.Clamp(
            (_elapsedTime - _delay) / AnimationDuration,
            0f,
            1f);

        // Ease-out cubic interpolation.
        progress = 1f - MathF.Pow(1f - progress, 3f);

        Vector2 currentPosition = Vector2.Lerp(
            _startPosition,
            _targetPosition,
            progress);

        SetPosition(currentPosition);
    }

    /// <summary>
    /// Moves the card to a new position on the table.
    /// </summary>
    /// <param name="newPosition">The new position in virtual table coordinates.</param>
    public void SetPosition(Vector2 newPosition)
    {
        Bounds = new Rectangle((int)newPosition.X, (int)newPosition.Y, GameDimensions.Width, GameDimensions.Height);
    }

    /// <summary>
    /// Draws the card texture at its current bounds.
    /// </summary>
    /// <param name="spriteBatch">The active sprite batch.</param>
    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_texture, Bounds, Color.White);
    }

    
}
