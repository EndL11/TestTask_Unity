using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Button))]
public class CardUI : MonoBehaviour, IPointerClickHandler {
  [SerializeField] private TMP_Text rankText;
  [SerializeField] private TMP_Text suitText;
  [SerializeField] private Image cardImage;
  [SerializeField] private Image suitImage;

  private Card card;
  private bool isInteractable = true;

  public Card Card {
    get { return card; }
  }

  public void SetCard(Card _card) {
    card = _card;
    UpdateVisuals();
  }

  private void UpdateVisuals() {
    if (card == null) return;

    if (rankText != null) rankText.text = GetRankString(card.rank);
    if (suitText != null) suitText.text = GetSuitSymbol(card.suit);

    Color suitColor = (card.suit == CardSuit.Hearts || card.suit == CardSuit.Diamonds) ? Color.red : Color.black;
    if (suitText != null) suitText.color = suitColor;
    if (rankText != null) rankText.color = suitColor;

    if (cardImage != null) {
      if (card.isTrump) {
        cardImage.color = new Color(1f, 1f, 0.8f);
      } else {
        cardImage.color = Color.white;
      }
    }
  }

  private string GetRankString(CardRank rank) {
    switch (rank) {
      case CardRank.Jack: return "J";
      case CardRank.Queen: return "Q";
      case CardRank.King: return "K";
      case CardRank.Ace: return "A";
      default: return ((int)rank).ToString();
    }
  }

  private string GetSuitSymbol(CardSuit suit) {
    switch (suit) {
      case CardSuit.Spades: return "♠";
      case CardSuit.Hearts: return "♥";
      case CardSuit.Diamonds: return "♦";
      case CardSuit.Clubs: return "♣";
      default: return "";
    }
  }

  public void SetInteractable(bool interactable) {
    isInteractable = interactable;
  }

  public void OnPointerClick(PointerEventData eventData) {
    if (!isInteractable) return;
    
    if (GameUIManager.Instance != null) {
      GameUIManager.Instance.OnCardClicked(this);
    }
  }
}

