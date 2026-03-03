using UnityEngine;

public class AudioManager : MonoBehaviour {
  public static AudioManager Instance;
  
  [SerializeField] private AudioSource musicSource;
  [SerializeField] private AudioSource sfxSource;
  
  [SerializeField] private AudioClip cardPlaySound;
  [SerializeField] private AudioClip cardTakeSound;
  [SerializeField] private AudioClip winSound;
  
  private void Awake() {
    if (Instance != null) {
      Destroy(gameObject);
      return;
    }
    Instance = this;
    DontDestroyOnLoad(gameObject);
  }
  
  public void PlayCardSound() {
    if (cardPlaySound != null && sfxSource != null) {
      sfxSource.PlayOneShot(cardPlaySound);
    }
  }
  
  public void PlayTakeSound() {
    if (cardTakeSound != null && sfxSource != null) {
      sfxSource.PlayOneShot(cardTakeSound);
    }
  }
  
  public void PlayWinSound() {
    if (winSound != null && sfxSource != null) {
      sfxSource.PlayOneShot(winSound);
    }
  }
  
  public void SetMusicVolume(float volume) {
    if (musicSource != null) {
      musicSource.volume = volume;
    }
  }
  
  public void SetSFXVolume(float volume) {
    if (sfxSource != null) {
      sfxSource.volume = volume;
    }
  }
}

