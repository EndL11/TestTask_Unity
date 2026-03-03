using System;

public static class GameEvents {
  public static Action<Card> OnCardPlayed;
  public static Action<Card> OnCardDefended;
  public static Action<int> OnPlayerTurnChanged;
  public static Action OnRoundEnded;
  public static Action<int> OnGameOver;
  public static Action OnHandRefreshed;
}

