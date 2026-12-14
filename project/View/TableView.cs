
namespace project.View;

using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using project.Constants;
using project.Entities;
using project.Localization;

/// <summary>
/// Renders the Blackjack table, cards, and round status.
/// </summary>
public class TableView : IViewComponent
{
    private readonly DeckView _deck;
    private readonly GameWindow _window;

    private readonly Texture2D _background;
    private readonly LoadLanguage _texts;
    private readonly List<CardView> _cards = new();
    public Button DrawButton { get; }
    public Button StayButton { get; }
    private float _nextDealDelay = 0f;
    private int _displayedDealerCards;
    private int _displayedPlayerCards;


    /// <summary>
    /// Creates the table view with its deck and game window.
    /// </summary>
    public TableView(DeckView deck, GameWindow window,
        GraphicsDevice graphicsDevice,
        LoadLanguage texts,
        ContentManager content)
    {
        ArgumentNullException.ThrowIfNull(deck);
        ArgumentNullException.ThrowIfNull(window);
        ArgumentNullException.ThrowIfNull(graphicsDevice);
        ArgumentNullException.ThrowIfNull(texts);
        ArgumentNullException.ThrowIfNull(content);

        var font = content.Load<SpriteFont>("Fonts/Menu");
        _background = new Texture2D(graphicsDevice, 1, 1);
        _background.SetData(new[] { Color.White });

        _deck = deck;
        _window = window;
        _texts = texts;

        DrawButton = new Button(
            new Rectangle(1600, 200, 240, 60),
            texts.Get("Draw.Button"),
            _background,
            font);
        
        StayButton = new Button(
            new Rectangle(1600, 280, 240, 60),
            texts.Get("Stay.Button"),
            _background,
            font);

        _texts.LanguageChanged += UpdateTexts;
    }

    /// <summary>
    /// Updates the displayed cards and round status.
    /// </summary>
    public void ShowRound(Round round)
    {
        ArgumentNullException.ThrowIfNull(round);

        _cards.Clear();
        _displayedDealerCards = 0;
        _displayedPlayerCards = 0;
        _nextDealDelay = 0f;

        AddHand(
            round.Dealer.Hand,
            ref _displayedDealerCards,
            GameDimensions.DealerHandPosition,
            !round.IsFinished,
            staggerCards: true);

        AddHand(
            round.Player.Hand,
            ref _displayedPlayerCards,
            GameDimensions.PlayerHandPosition,
            staggerCards:true);

    }

    /// <summary>
    /// Draws the deck and all visible cards.
    /// </summary>
    public void Draw(SpriteBatch spriteBatch)
    {
        DrawButton.Draw(spriteBatch);
        StayButton.Draw(spriteBatch);
        _deck.Draw(spriteBatch);

        foreach (CardView card in _cards)
        {
            card.Draw(spriteBatch);
        }
    }

    private void UpdateTexts()
    {
        DrawButton.Text = _texts.Get("Draw.Button");
        StayButton.Text = _texts.Get("Stay.settings");
    }


    public void Update(GameTime gameTime, Round round)
    {
        AddHand(
            round.Dealer.Hand,
            ref _displayedDealerCards,
            GameDimensions.DealerHandPosition,
            !round.IsFinished);

        AddHand(
            round.Player.Hand,
            ref _displayedPlayerCards,
            GameDimensions.PlayerHandPosition);

        foreach (CardView card in _cards)
        {
            card.Update(gameTime);
        }
    }

    /// <summary>
    /// Creates and positions the card views for a hand.
    /// </summary>
    private void AddHand(
        IReadOnlyList<Card> hand,
        ref int displayedCount,
        Vector2 position,
        bool hideHoleCard = false,
        bool staggerCards = false)
    {
        while (displayedCount < hand.Count)
        {
            int index = displayedCount;

            Vector2 targetPosition = position;
            targetPosition.X += index * GameDimensions.HandCardSpacing;

            _cards.Add(new CardView(
            hand[index],
            GameDimensions.DeckDefaultPosition,
            targetPosition,
            hideHoleCard && index == 1,
            staggerCards ? _nextDealDelay : 0f));

             displayedCount++;

           if (staggerCards)
            {
                _nextDealDelay += 0.15f;
            }
        }
    }
}
