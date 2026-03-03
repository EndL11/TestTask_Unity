using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using Photon.Pun;
using Photon.Realtime;

public class GameUIManager : MonoBehaviour {
  public static GameUIManager Instance;

  [SerializeField] private Transform handContainer;
  [SerializeField] private Transform tableContainer;
  [SerializeField] private GameObject cardPrefab;
  [SerializeField] private TMP_Text trumpText;
  [SerializeField] private TMP_Text deckCountText;
  [SerializeField] private TMP_Text gameStateText;
  [SerializeField] private TMP_Text attackCardsText;
  [SerializeField] private TMP_Text defenseCardsText;
  [SerializeField] private Button takeButton;
  [SerializeField] private Button passButton;
  [SerializeField] private GameObject gameOverPanel;
  [SerializeField] private TMP_Text gameOverText;
  [SerializeField] private Button backToMenuButton;

  private List<CardUI> handCards;
  private List<CardUI> tableCards;
  private CardUI selectedCard;
  private int selectedAttackCardIndex = -1;

  private void Awake() {
    if (Instance != null && Instance != this) {
      Destroy(gameObject);
      return;
    }
    Instance = this;
    handCards = new List<CardUI>();
    tableCards = new List<CardUI>();
  }

  private void Start() {
    if (takeButton != null) {
      takeButton.onClick.AddListener(OnTakeButtonClicked);
    }
    if (passButton != null) {
      passButton.onClick.AddListener(OnPassButtonClicked);
    }
    if (backToMenuButton != null) {
      backToMenuButton.onClick.AddListener(OnBackToMenuClicked);
    }
    if (gameOverPanel != null) {
      gameOverPanel.SetActive(false);
    }
    Invoke("RefreshHand", 1f);
  }

  private void Update() {
    UpdateUI();
  }

  private void UpdateUI() {
    if (gameStateText) {
      int actorNumber = PhotonNetwork.LocalPlayer.ActorNumber;
      if (DurakGameManager.Instance.IsAttacker(actorNumber)) {
        gameStateText.text = "Your Turn (Attack)";
        gameStateText.color = new Color(1f, 0.5f, 0f);
      } else if (DurakGameManager.Instance.IsDefender(actorNumber)) {
        gameStateText.text = "Your Turn (Defend)";
        gameStateText.color = new Color(0f, 0.5f, 1f);
      } else {
        gameStateText.text = "Waiting...";
        gameStateText.color = Color.gray;
      }
    }
    
    if (takeButton != null) {
      takeButton.gameObject.SetActive(DurakGameManager.Instance.IsDefender(PhotonNetwork.LocalPlayer.ActorNumber));
    }
    
    if (passButton != null) {
      passButton.gameObject.SetActive(DurakGameManager.Instance.IsAttacker(PhotonNetwork.LocalPlayer.ActorNumber));
    }

    UpdateTableCards();
  }

  private void UpdateTableCards() {
    foreach (CardUI cardUI in tableCards) {
      Destroy(cardUI.gameObject);
    }
    tableCards.Clear();

    List<Card> attackCards = DurakGameManager.Instance.GetAttackCards();
    Dictionary<int, Card> defenseCards = DurakGameManager.Instance.GetDefenseCards();
    
    for (int i = 0; i < attackCards.Count; i++) {
      GameObject attackObj = Instantiate(cardPrefab, tableContainer);
      CardUI attackCardUI = attackObj.GetComponent<CardUI>();
      attackCardUI.SetCard(attackCards[i]);
      
      bool isDefender = DurakGameManager.Instance.IsDefender(PhotonNetwork.LocalPlayer.ActorNumber);
      bool isDefended = defenseCards.ContainsKey(i);
      
      if (isDefender && !isDefended) {
        attackCardUI.SetInteractable(true);
        int capturedIndex = i;
        attackCardUI.GetComponent<UnityEngine.UI.Button>().onClick.AddListener(() => OnAttackCardSelected(capturedIndex));
      } else {
        attackCardUI.SetInteractable(false);
      }
      
      if (selectedAttackCardIndex == i && isDefender) {
        attackCardUI.GetComponent<UnityEngine.UI.Image>().color = Color.yellow;
      }
      
      tableCards.Add(attackCardUI);
      
      if (defenseCards.ContainsKey(i)) {
        GameObject defenseObj = Instantiate(cardPrefab, tableContainer);
        CardUI defenseCardUI = defenseObj.GetComponent<CardUI>();
        defenseCardUI.SetCard(defenseCards[i]);
        defenseCardUI.SetInteractable(false);
        defenseCardUI.GetComponent<UnityEngine.UI.Image>().color = new Color(0.8f, 1f, 0.8f);
        tableCards.Add(defenseCardUI);
      }
    }
  }

  public void RefreshHand() {
    foreach (CardUI cardUI in handCards) {
      Destroy(cardUI.gameObject);
    }
    handCards.Clear();

    PlayerHand hand = DurakGameManager.Instance.GetLocalPlayerHand();
    if (hand != null) {
      foreach (Card card in hand.GetAllCards()) {
        GameObject cardObj = Instantiate(cardPrefab, handContainer);
        CardUI cardUI = cardObj.GetComponent<CardUI>();
        cardUI.SetCard(card);
        handCards.Add(cardUI);
      }
    }
  }

  public void OnCardClicked(CardUI cardUI) {
    if (DurakGameManager.Instance == null) return;
    if (DurakGameManager.Instance.CurrentState == GameState.GameOver) return;

    int actorNumber = PhotonNetwork.LocalPlayer.ActorNumber;
    
    if (DurakGameManager.Instance.IsAttacker(actorNumber)) {
      if (DurakGameManager.Instance.CanAddCard(cardUI.Card)) {
        PlayAttackCard(cardUI);
      } else {
        Debug.Log("Cannot add this card - wrong rank!");
      }
    } else if (DurakGameManager.Instance.IsDefender(actorNumber)) {
      if (selectedAttackCardIndex >= 0) {
        PlayDefenseCard(cardUI);
      } else {
        Debug.Log("Select an attack card to defend first!");
      }
    }
  }
  
  private void OnAttackCardSelected(int index) {
    selectedAttackCardIndex = index;
    Debug.Log($"Selected attack card {index} to defend");
  }

  private void PlayAttackCard(CardUI cardUI) {
    PhotonView pv = DurakGameManager.Instance.GetComponent<PhotonView>();
    pv.RPC("PlayCard", RpcTarget.All, PhotonNetwork.LocalPlayer.ActorNumber, (int)cardUI.Card.suit, (int)cardUI.Card.rank);
  }

  private void PlayDefenseCard(CardUI cardUI) {
    PhotonView pv = DurakGameManager.Instance.GetComponent<PhotonView>();
    pv.RPC("DefendCard", RpcTarget.All, PhotonNetwork.LocalPlayer.ActorNumber, (int)cardUI.Card.suit, (int)cardUI.Card.rank, selectedAttackCardIndex);
    selectedAttackCardIndex = -1;
  }

  private void OnTakeButtonClicked() {
    PhotonView pv = DurakGameManager.Instance.GetComponent<PhotonView>();
    pv.RPC("TakeCards", RpcTarget.All, PhotonNetwork.LocalPlayer.ActorNumber);
  }

  private void OnPassButtonClicked() {
    PhotonView pv = DurakGameManager.Instance.GetComponent<PhotonView>();
    pv.RPC("PassTurn", RpcTarget.All);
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
  
  public void ShowGameOver(int winnerActorNumber) {
    if (gameOverPanel != null) {
      gameOverPanel.SetActive(true);
    }
    
    if (gameOverText != null) {
      string winnerName = GetPlayerName(winnerActorNumber);
      if (winnerActorNumber == PhotonNetwork.LocalPlayer.ActorNumber) {
        gameOverText.text = "You Won!";
        SaveData.SaveWin();
      } else {
        gameOverText.text = $"{winnerName} Won!";
        SaveData.SaveLoss();
      }
    }
  }
  
  private string GetPlayerName(int actorNumber) {
    foreach (Player player in PhotonNetwork.PlayerList) {
      if (player.ActorNumber == actorNumber) {
        return player.NickName;
      }
    }
    return "Player " + actorNumber;
  }
  
  private void OnBackToMenuClicked() {
    PhotonNetwork.LeaveRoom();
    PhotonNetwork.LoadLevel(0);
  }
}
