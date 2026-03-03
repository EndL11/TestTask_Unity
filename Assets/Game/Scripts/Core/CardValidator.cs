using System.Collections.Generic;

public class CardValidator {
  public static bool CanPlayCard(Card card, Card attackCard, CardSuit trumpSuit) {
    if (attackCard == null) {
      return true;
    }
    
    if (card.suit == attackCard.suit) {
      return card.rank > attackCard.rank;
    }
    
    if (card.suit == trumpSuit && attackCard.suit != trumpSuit) {
      return true;
    }
    
    return false;
  }

  public static bool ValidateMove(int actorNumber, Card card, PlayerHand hand) {
    if (hand == null) {
      return false;
    }
    
    List<Card> cards = hand.GetAllCards();
    foreach (Card c in cards) {
      if (c.suit == card.suit && c.rank == card.rank) {
        return true;
      }
    }
    
    return false;
  }
}

