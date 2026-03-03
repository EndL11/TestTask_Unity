using Michsky.UI.ModernUIPack;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Managers
{
    using System.Collections;
    using UI;
    using UnityEngine.Events;

    public class TimerManager_ON_RPC : MonoBehaviourPunCallbacks
    {
        public static TimerManager_ON_RPC Instance;

        [SerializeField] private GameConfig config;
        [SerializeField] private TimerUI timerUI;

        private double turnEndTime;
        private bool timerRunning;

        private UnityEvent onTimerFinished = new();

        private Coroutine timerCoro;

        private void Awake()
        {
            Instance = this;
        }

        public void StartTurn()
        {
            if (!PhotonNetwork.IsMasterClient)
                return;

            turnEndTime = PhotonNetwork.Time + config.TURN_DURATION;
            timerRunning = true;

            photonView.RPC(nameof(SyncTurnTimerRPC), RpcTarget.Others, turnEndTime);

            if (timerCoro != null)
                StopCoroutine(timerCoro);

            timerCoro = StartCoroutine(TimerCoroutine());
        }

        #region "RPC"
        [PunRPC]
        private void SyncTurnTimerRPC(double endTime, PhotonMessageInfo info)
        {
            if (!info.Sender.IsMasterClient)
            {
                Debug.LogWarning("Timer RPC from non-master rejected");
                return;
            }

            turnEndTime = endTime;

            if (!timerRunning)
            {
                timerRunning = true;
                double remaining = turnEndTime - PhotonNetwork.Time;
                timerUI.SetTime((float)Mathf.Max(0, (float)remaining));

                if (timerCoro != null)
                    StopCoroutine(timerCoro);

                timerCoro = StartCoroutine(TimerCoroutine());
            }
        }
        #endregion

        private IEnumerator TimerCoroutine()
        {
            var awaiter = new WaitForSeconds(1f);

            double remaining = turnEndTime - PhotonNetwork.Time;

            while (remaining > 0)
            {
                if (PhotonNetwork.IsMasterClient)
                {
                    OnTurnExpired();
                }

                timerUI.SetTime((float)Mathf.Max(0, (float)remaining));

                remaining -= 1f;

                yield return awaiter;
            }

            timerRunning = false;           
        }

        private void OnTurnExpired()
        {
            // moving to next player and next turn
            onTimerFinished?.Invoke();

            timerRunning = false;
        }

        // Master migration
        public override void OnMasterClientSwitched(Player newMasterClient)
        {
            if (PhotonNetwork.IsMasterClient && timerRunning)
            {
                double remaining = turnEndTime - PhotonNetwork.Time;

                if (remaining <= 0)
                {
                    OnTurnExpired();
                }
            }
        }
    }
}