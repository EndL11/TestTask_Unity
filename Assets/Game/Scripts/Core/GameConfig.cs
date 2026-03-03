using UnityEngine;

[CreateAssetMenu(fileName = "GameConfig", menuName = "Game/Config")]
public class GameConfig : ScriptableObject {
  [Header("Game Rules")]
  public int INITIAL_HAND_SIZE = 6;
  public int MAX_HAND_SIZE = 6;
  public int TOTAL_CARDS = 36;
  
  [Header("Timing")]
  public float TURN_TIME_LIMIT = 60f;
  public float CARD_ANIMATION_DURATION = 0.3f;
  
  [Header("Network")]
  public int MAX_PLAYERS = 2;
  public int GAME_SCENE_INDEX = 1;

    [Header("Timer")]
    public int TURN_DURATION = 30;
}

