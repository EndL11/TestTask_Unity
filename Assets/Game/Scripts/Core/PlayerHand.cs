using System.Collections.Generic;

public class PlayerHand {
  private List<Card> cards;

  public int CardCount {
    get { return cards.Count; }
  }

  public PlayerHand() {
    cards = new List<Card>();
  }

  public void AddCard(Card card) {
    cards.Add(card);
    SortHand();
  }

  public void RemoveCard(Card card) {
    for (int i = cards.Count - 1; i >= 0; i--) {
      if (cards[i].suit == card.suit && cards[i].rank == card.rank) {
        cards.RemoveAt(i);
        break;
      }
    }
  }

  public Card GetCard(int index) {
    if (index >= 0 && index < cards.Count) {
      return cards[index];
    }
    return null;
  }

  public List<Card> GetAllCards() {
    return new List<Card>(cards);
  }

  public void Clear() {
    cards.Clear();
  }

  private void SortHand() {
    cards.Sort((a, b) => {
      if (a.suit != b.suit) {
        return a.suit.CompareTo(b.suit);
      }
      return a.rank.CompareTo(b.rank);
    });
  }
}

