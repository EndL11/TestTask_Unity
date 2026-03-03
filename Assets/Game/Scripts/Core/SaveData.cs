using UnityEngine;

public class SaveData {
  private const string WINS_KEY = "PlayerWins";
  private const string LOSSES_KEY = "PlayerLosses";
  private const string TOTAL_GAMES_KEY = "TotalGames";
  
  public static void SaveWin() {
    int wins = PlayerPrefs.GetInt(WINS_KEY, 0);
    wins++;
    PlayerPrefs.SetInt(WINS_KEY, wins);
    
    int totalGames = PlayerPrefs.GetInt(TOTAL_GAMES_KEY, 0);
    totalGames++;
    PlayerPrefs.SetInt(TOTAL_GAMES_KEY, totalGames);
  }
  
  public static void SaveLoss() {
    int losses = PlayerPrefs.GetInt(LOSSES_KEY, 0);
    losses++;
    PlayerPrefs.SetInt(LOSSES_KEY, losses);
    
    int totalGames = PlayerPrefs.GetInt(TOTAL_GAMES_KEY, 0);
    totalGames++;
    PlayerPrefs.SetInt(TOTAL_GAMES_KEY, totalGames);
  }
  
  public static int GetWins() {
    return PlayerPrefs.GetInt(WINS_KEY, 0);
  }
  
  public static int GetLosses() {
    return PlayerPrefs.GetInt(LOSSES_KEY, 0);
  }
  
  public static int GetTotalGames() {
    return PlayerPrefs.GetInt(TOTAL_GAMES_KEY, 0);
  }
  
  public static float GetWinRate() {
    int totalGames = GetTotalGames();
    if (totalGames == 0) return 0f;
    return (float)GetWins() / totalGames;
  }
}

