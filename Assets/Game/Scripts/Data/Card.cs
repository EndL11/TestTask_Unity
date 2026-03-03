[System.Serializable]
public class Card {
  public CardSuit suit;
  public CardRank rank;
  public bool isTrump;

  public Card(CardSuit _suit, CardRank _rank, bool _isTrump = false) {
    suit = _suit;
    rank = _rank;
    isTrump = _isTrump;
  }

  public bool CanBeat(Card attackCard, CardSuit trumpSuit) {
    bool thisIsTrump = (suit == trumpSuit);
    bool attackIsTrump = (attackCard.suit == trumpSuit);
    
    if (thisIsTrump && !attackIsTrump) {
      return true;
    }
    
    if (suit == attackCard.suit) {
      return rank > attackCard.rank;
    }
    
    return false;
  }

  public string GetCardName() {
    return $"{rank} of {suit}";
  }
}

