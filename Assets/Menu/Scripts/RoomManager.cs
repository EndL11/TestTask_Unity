using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using UnityEngine.SceneManagement;
using System.IO;

public class RoomManager : MonoBehaviourPunCallbacks {
  public static RoomManager Instance;

  private void Awake() {
    if (Instance) {
      Destroy(gameObject);
      return;
    }
    DontDestroyOnLoad(gameObject);
    Instance = this;
  }

  public override void OnEnable() {
    base.OnEnable();
    SceneManager.sceneLoaded += OnSceneLoaded;
  }

  public override void OnDisable() {
    base.OnDisable();
  }

  void OnSceneLoaded(Scene scene, LoadSceneMode loadSceneMode) {
    if (scene.buildIndex == 1) {
      GameObject gameManager = GameObject.Find("DurakGameManager");
      if (gameManager == null) {
        gameManager = new GameObject("DurakGameManager");
        PhotonView photonView = gameManager.AddComponent<PhotonView>();
        photonView.ViewID = 1;
        gameManager.AddComponent<DurakGameManager>();
      }
    }
  }
}
