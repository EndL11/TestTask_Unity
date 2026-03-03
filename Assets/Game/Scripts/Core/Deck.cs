using System.Collections.Generic;
using UnityEngine;

public class Deck {
  private List<Card> cards;
  private CardSuit trumpSuit;

  public CardSuit TrumpSuit {
    get { return trumpSuit; }
  }

  public int CardCount {
    get { return cards.Count; }
  }

  public Deck() {
    cards = new List<Card>();
    InitializeDeck();
  }

  private void InitializeDeck() {
    cards.Clear();
    foreach (CardSuit suit in System.Enum.GetValues(typeof(CardSuit))) {
      foreach (CardRank rank in System.Enum.GetValues(typeof(CardRank))) {
        cards.Add(new Card(suit, rank));
      }
    }
  }

  public void Shuffle() {
    for (int i = cards.Count - 1; i > 0; i--) {
      int randomIndex = Random.Range(0, i + 1);
      Card temp = cards[i];
      cards[i] = cards[randomIndex];
      cards[randomIndex] = temp;
    }
    
    if (cards.Count > 0) {
      trumpSuit = cards[0].suit;
      foreach (Card card in cards) {
        card.isTrump = (card.suit == trumpSuit);
      }
    }
  }

  public Card DrawCard() {
    if (cards.Count == 0) {
      return null;
    }
    Card drawnCard = cards[0];
    cards.RemoveAt(0);
    return drawnCard;
  }

  public Card GetTrumpCard() {
    if (cards.Count > 0) {
      return cards[0];
    }
    return null;
  }
}

