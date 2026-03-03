using Photon.Pun;
using Photon.Realtime;
using System.Collections.Generic;
using UnityEngine;

public class DurakGameManager : MonoBehaviourPunCallbacks {
  public static DurakGameManager Instance;

  private Deck deck;
  private Dictionary<int, PlayerHand> playerHands;
  private List<Card> attackCards;
  private Dictionary<int, Card> defenseCards;
  private GameState currentState;
  private int attackerIndex;
  private int defenderIndex;
  private PhotonView pv;
  private int winnerActorNumber = -1;

  public GameState CurrentState {
    get { return currentState; }
  }

  public CardSuit TrumpSuit {
    get { return deck != null ? deck.TrumpSuit : CardSuit.Spades; }
  }

  public int DeckCount {
    get { return deck != null ? deck.CardCount : 0; }
  }

  private void Awake() {
    if (Instance != null && Instance != this) {
      Destroy(gameObject);
      return;
    }
    Instance = this;
    pv = GetComponent<PhotonView>();
    playerHands = new Dictionary<int, PlayerHand>();
    attackCards = new List<Card>();
    defenseCards = new Dictionary<int, Card>();
  }

  private void Start() {
    if (PhotonNetwork.IsMasterClient) {
      Invoke("InitializeGame", 0.5f);
    }
  }

  private void InitializeGame() {
    deck = new Deck();
    deck.Shuffle();
    currentState = GameState.DealingCards;
    
    DealInitialCards();
    
    attackerIndex = 0;
    defenderIndex = 1;
    currentState = GameState.PlayerTurn;
    
    pv.RPC("SyncGameState", RpcTarget.Others, (int)currentState, attackerIndex, defenderIndex);
  }

  private void DealInitialCards() {
    Player[] players = PhotonNetwork.PlayerList;
    foreach (Player player in players) {
      PlayerHand hand = new PlayerHand();
      for (int i = 0; i < 6; i++) {
        Card card = deck.DrawCard();
        if (card != null) {
          hand.AddCard(card);
        }
      }
      playerHands[player.ActorNumber] = hand;
    }
    
    SyncAllHands();
  }

  private void SyncAllHands() {
    foreach (var kvp in playerHands) {
      int actorNumber = kvp.Key;
      List<Card> cards = kvp.Value.GetAllCards();
      int[] suits = new int[cards.Count];
      int[] ranks = new int[cards.Count];
      
      for (int i = 0; i < cards.Count; i++) {
        suits[i] = (int)cards[i].suit;
        ranks[i] = (int)cards[i].rank;
      }
      
      pv.RPC("SyncPlayerHand", RpcTarget.All, actorNumber, suits, ranks);
    }
  }

  [PunRPC]
  public void SyncGameState(int state, int attacker, int defender) {
    currentState = (GameState)state;
    attackerIndex = attacker;
    defenderIndex = defender;
    
    if (deck == null) {
      deck = new Deck();
    }
  }

  [PunRPC]
  public void SyncPlayerHand(int actorNumber, int[] suits, int[] ranks) {
    if (!playerHands.ContainsKey(actorNumber)) {
      playerHands[actorNumber] = new PlayerHand();
    }
    
    playerHands[actorNumber].Clear();
    for (int i = 0; i < suits.Length; i++) {
      Card card = new Card((CardSuit)suits[i], (CardRank)ranks[i]);
      playerHands[actorNumber].AddCard(card);
    }
    
    if (GameUIManager.Instance != null && actorNumber == PhotonNetwork.LocalPlayer.ActorNumber) {
      GameUIManager.Instance.RefreshHand();
    }
  }

  public PlayerHand GetPlayerHand(int actorNumber) {
    if (playerHands.ContainsKey(actorNumber)) {
      return playerHands[actorNumber];
    }
    return null;
  }

  public PlayerHand GetLocalPlayerHand() {
    return GetPlayerHand(PhotonNetwork.LocalPlayer.ActorNumber);
  }

  [PunRPC]
  public void PlayCard(int actorNumber, int cardSuit, int cardRank) {
    PlayerHand hand = GetPlayerHand(actorNumber);
    if (hand != null) {
      Card card = new Card((CardSuit)cardSuit, (CardRank)cardRank);
      attackCards.Add(card);
      hand.RemoveCard(card);
      
      Debug.Log($"Player {actorNumber} played {card.GetCardName()}");
      
      if (GameUIManager.Instance != null && actorNumber == PhotonNetwork.LocalPlayer.ActorNumber) {
        GameUIManager.Instance.RefreshHand();
      }
    }
  }

  [PunRPC]
  public void DefendCard(int actorNumber, int cardSuit, int cardRank, int attackCardIndex) {
    PlayerHand hand = GetPlayerHand(actorNumber);
    if (hand != null && attackCardIndex >= 0 && attackCardIndex < attackCards.Count) {
      Card defenseCard = new Card((CardSuit)cardSuit, (CardRank)cardRank);
      Card attackCard = attackCards[attackCardIndex];
      
      if (defenseCard.CanBeat(attackCard, TrumpSuit)) {
        defenseCards[attackCardIndex] = defenseCard;
        hand.RemoveCard(defenseCard);
        Debug.Log($"Player {actorNumber} defended {attackCard.GetCardName()} with {defenseCard.GetCardName()}");
      } else {
        Debug.Log($"Cannot beat! {defenseCard.GetCardName()} cannot beat {attackCard.GetCardName()}");
        return;
      }
      
      if (GameUIManager.Instance != null && actorNumber == PhotonNetwork.LocalPlayer.ActorNumber) {
        GameUIManager.Instance.RefreshHand();
      }
    }
  }

  [PunRPC]
  public void TakeCards(int actorNumber) {
    PlayerHand hand = GetPlayerHand(actorNumber);
    if (hand != null) {
      foreach (Card card in attackCards) {
        hand.AddCard(card);
      }
      foreach (Card card in defenseCards.Values) {
        hand.AddCard(card);
      }
      attackCards.Clear();
      defenseCards.Clear();
      EndRound(false);
      
      if (GameUIManager.Instance != null && actorNumber == PhotonNetwork.LocalPlayer.ActorNumber) {
        GameUIManager.Instance.RefreshHand();
      }
    }
  }

  [PunRPC]
  public void PassTurn() {
    if (attackCards.Count == defenseCards.Count && attackCards.Count > 0) {
      attackCards.Clear();
      defenseCards.Clear();
      EndRound(true);
    }
  }

  private void EndRound(bool defenseSuccessful) {
    if (defenseSuccessful) {
      attackerIndex = defenderIndex;
      defenderIndex = (defenderIndex + 1) % PhotonNetwork.PlayerList.Length;
    } else {
      defenderIndex = (defenderIndex + 1) % PhotonNetwork.PlayerList.Length;
    }
    
    RefillHands();
    CheckWinCondition();
    
    currentState = GameState.PlayerTurn;
    
    if (PhotonNetwork.IsMasterClient) {
      pv.RPC("SyncGameState", RpcTarget.Others, (int)currentState, attackerIndex, defenderIndex);
      SyncAllHands();
    }
  }

  private void RefillHands() {
    if (!PhotonNetwork.IsMasterClient) return;
    
    Player[] players = PhotonNetwork.PlayerList;
    
    PlayerHand attackerHand = GetPlayerHand(players[attackerIndex].ActorNumber);
    if (attackerHand != null) {
      while (attackerHand.CardCount < 6 && deck.CardCount > 0) {
        Card card = deck.DrawCard();
        if (card != null) {
          attackerHand.AddCard(card);
        }
      }
    }
    
    PlayerHand defenderHand = GetPlayerHand(players[defenderIndex].ActorNumber);
    if (defenderHand != null) {
      while (defenderHand.CardCount < 6 && deck.CardCount > 0) {
        Card card = deck.DrawCard();
        if (card != null) {
          defenderHand.AddCard(card);
        }
      }
    }
  }

  private void CheckWinCondition() {
    if (deck.CardCount > 0) return;
    
    Player[] players = PhotonNetwork.PlayerList;
    foreach (Player player in players) {
      PlayerHand hand = GetPlayerHand(player.ActorNumber);
      if (hand != null && hand.CardCount == 0) {
        int otherPlayerIndex = (player.ActorNumber == players[0].ActorNumber) ? 1 : 0;
        winnerActorNumber = players[otherPlayerIndex].ActorNumber;
        currentState = GameState.GameOver;
        
        if (PhotonNetwork.IsMasterClient) {
          pv.RPC("AnnounceWinner", RpcTarget.All, winnerActorNumber);
        }
        return;
      }
    }
  }

  [PunRPC]
  public void AnnounceWinner(int winnerActor) {
    winnerActorNumber = winnerActor;
    currentState = GameState.GameOver;
    Debug.Log($"Game Over! Winner: Player {winnerActor}");
    
    if (GameUIManager.Instance != null) {
      GameUIManager.Instance.ShowGameOver(winnerActor);
    }
  }

  public bool IsAttacker(int actorNumber) {
    Player[] players = PhotonNetwork.PlayerList;
    if (attackerIndex >= 0 && attackerIndex < players.Length) {
      return players[attackerIndex].ActorNumber == actorNumber;
    }
    return false;
  }

  public bool IsDefender(int actorNumber) {
    Player[] players = PhotonNetwork.PlayerList;
    if (defenderIndex >= 0 && defenderIndex < players.Length) {
      return players[defenderIndex].ActorNumber == actorNumber;
    }
    return false;
  }

  public List<Card> GetTableCards() {
    List<Card> allCards = new List<Card>();
    allCards.AddRange(attackCards);
    allCards.AddRange(defenseCards.Values);
    return allCards;
  }

  public List<Card> GetAttackCards() {
    return new List<Card>(attackCards);
  }

  public Dictionary<int, Card> GetDefenseCards() {
    return new Dictionary<int, Card>(defenseCards);
  }
  
  public Card GetAttackCardAt(int index) {
    if (index >= 0 && index < attackCards.Count) {
      return attackCards[index];
    }
    return null;
  }
  
  public bool IsAttackCardDefended(int index) {
    return defenseCards.ContainsKey(index);
  }
  
  public Card GetDefenseCardFor(int attackIndex) {
    if (defenseCards.ContainsKey(attackIndex)) {
      return defenseCards[attackIndex];
    }
    return null;
  }

  public bool CanAddCard(Card card) {
    if (attackCards.Count == 0) return true;
    
    foreach (Card attackCard in attackCards) {
      if (attackCard.rank == card.rank) return true;
    }
    foreach (KeyValuePair<int, Card> defenseCard in defenseCards) {
      if (defenseCard.Value.rank == card.rank) return true;
    }
    
    return false;
  }

  public int GetWinner() {
    return winnerActorNumber;
  }
}
